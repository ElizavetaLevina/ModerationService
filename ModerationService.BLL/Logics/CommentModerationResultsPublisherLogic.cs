using System.Collections.Concurrent;
using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.Mappings;

namespace ModerationService.BLL.Logics
{
    public class CommentModerationResultsPublisherLogic(
        IProducer<string, string> producer,
        ICommentModerationResultsRepository commentModerationResultsRepository,
        IUnitOfWork unitOfWork,
        ILogger<CommentModerationResultsPublisherLogic> logger
    ) : ICommentModerationResultsPublisherLogic
    {
        private readonly IProducer<string, string> _producer = producer;
        private readonly ICommentModerationResultsRepository _commentModerationResultsRepository = commentModerationResultsRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<CommentModerationResultsPublisherLogic> _logger = logger;
        private const int DelaySeconds = 5;

        public async Task<int> PublishCommentModerationResults(string topic, CancellationToken token = default)
        {
	        var comments = await _commentModerationResultsRepository.GetModerationResultsBatch(token);
            var publishedIds = new ConcurrentBag<Guid>();
            var failedIds = new ConcurrentBag<Guid>();

            foreach (var comment in comments)
            {
                var message = new Message<string, string>()
                {
                    Key = comment.CommentId.ToString(),
                    Value = JsonSerializer.Serialize(comment.ToCommentModeratedEvent()),
                };

                try
                {
                    _producer.Produce(topic, message, (deliveryHandler) =>
	                    {
                            if (deliveryHandler.Error.IsError)
                            {
                                failedIds.Add(comment.MessageId);
                                _logger.LogError("Ошибка отправки результата модерации комментария {CommentMessageId}: {ErrorReason}", 
	                                comment.MessageId, 
	                                deliveryHandler.Error.Reason);
                            }
                            else
                                publishedIds.Add(comment.MessageId);
                        }
                    );
                }
                catch (Exception ex)
                {
                    failedIds.Add(comment.MessageId);
                    _logger.LogError(ex, "Ошибка отправки результата модерации комментария {CommentMessageId}", comment.MessageId);
                }
            }

            var queueLength = _producer.Flush(TimeSpan.FromSeconds(DelaySeconds));

            if (queueLength > 0)
                _logger.LogWarning("{CountMessages} сообщений не получили подтверждение из Kafka", queueLength);

            await _unitOfWork.BeginTransactionAsync(token);

            try
            {
                if (!failedIds.IsEmpty)
                    await _commentModerationResultsRepository.IncrementRetryCount(failedIds, token: token);

                if (!publishedIds.IsEmpty)
                {
                    var updatedIds = await _commentModerationResultsRepository.UpdateMessageStatusToSent(publishedIds, token);

                    foreach (var messageId in publishedIds)
                    {
                        if (!updatedIds.Contains(messageId))
                            _logger.LogWarning("Комментарий {MessageId} не найден при обновлении статуса", messageId);
                    }
                }

                await _unitOfWork.CommitAsync(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении результатов публикации в БД");
                await _unitOfWork.RollbackAsync(token);
                throw;
            }

            return publishedIds.Count;
        }
    }
}
