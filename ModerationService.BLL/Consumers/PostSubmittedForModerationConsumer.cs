using MassTransit;
using Microsoft.Extensions.Logging;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.DTO;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;

namespace ModerationService.BLL.Consumers
{
    /// <summary>
    /// Потребитель (consumer) сообщений о посте, поданном на модерацию.
    /// Реализует логику автоматической модерации и сохранения результата в базу данных
    /// </summary>
    public class PostSubmittedForModerationConsumer(
        IPostModerationResultsRepository moderationResultsRepository,
        IModerationLogic moderationLogic,
        IUnitOfWork unitOfWork,
        IPostProcessedMessageLogic messageLogic,
        ILogger<PostSubmittedForModerationConsumer> logger
    ) : IConsumer<PostSubmittedForModeration>
    {
        private readonly IPostModerationResultsRepository _moderationResultsRepository = moderationResultsRepository;
        private readonly IModerationLogic _moderationLogic = moderationLogic;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPostProcessedMessageLogic _messageLogic = messageLogic;
        private readonly ILogger<PostSubmittedForModerationConsumer> _logger = logger;		

        /// <summary>
        /// Обрабатывает входящее сообщение о посте, отправленного на модерацию.
        /// Проверяет обработано ли сообщение с указанным MessageId, выполняет модерацию и сохраняет результат в БД
        /// </summary>
        /// <param name="context">Контекст сообщения, содержащий данные поста</param>
        /// <returns>Задача, представляющая асинхронную операцию</returns>
        public async Task Consume(ConsumeContext<PostSubmittedForModeration> context)
        {
            PostSubmittedForModeration message = context.Message ?? throw new InvalidOperationException("ConsumeContext.Message is null");

            if (context.MessageId == null)
            {
	            _logger.LogWarning("Пришло сообщение без MessageId, пропущено");
	            return;
            }

            if (await _messageLogic.HasMessage(context.MessageId.Value, context.CancellationToken))
            {
                _logger.LogInformation("Сообщение с MessageId: {MessageId} уже было обработано", context.MessageId);
                return;
            }
            
            var isApproved = _moderationLogic.IsPostApproved(message.Title, message.TextPost);

            var moderationResult = new PostModerationResultDTO
            {
                PostPendingId = message.Id,
                Status = isApproved ? ModerationStatusEnum.Approved : ModerationStatusEnum.Rejected,
                RejectionReason = isApproved ? null : "Пост содержит нецензурную лексику",
            };

            await _unitOfWork.BeginTransactionAsync(context.CancellationToken);

            try
            {
                await _moderationResultsRepository.SaveModerationResult(moderationResult, context.CancellationToken);
                var countSaved = await _messageLogic.AddMessage(context.MessageId.Value, context.CancellationToken);
                if (countSaved > 0)
	            	await _unitOfWork.CommitAsync(context.CancellationToken);
                else
                {
	                await _unitOfWork.RollbackAsync(context.CancellationToken);
                    _logger.LogInformation("Сообщение {MessageId} уже было обработано", context.MessageId);
                }
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync(context.CancellationToken);
                _logger.LogError(ex, "Ошибка при обработки сообщения {MessageId}", context.MessageId);
                throw;
            }
        }
    }
}
