using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.DTO;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;
using System.Text.Json;

namespace ModerationService.BLL.Logics
{
    public class CommentModerationConsumerLogic(
        ICommentModerationResultsRepository commentModerationResultsRepository,
        IModerationLogic moderationLogic,
        ILogger<CommentModerationConsumerLogic> logger
    ) : ICommentModerationConsumerLogic
    {
        private readonly ICommentModerationResultsRepository _commentModerationResultsRepository = commentModerationResultsRepository;
        private readonly IModerationLogic _moderationLogic = moderationLogic;
        private readonly ILogger<CommentModerationConsumerLogic> _logger = logger;

        public async Task CommentModerate(ConsumeResult<string, string> consumeResult, CancellationToken token = default)
        {
	        var comment = JsonSerializer.Deserialize<CommentSubmittedForModeration>(consumeResult.Message.Value) 
	                      ?? throw new JsonException("Сообщение из Kafka пустое");

	        var hasMessage = await _commentModerationResultsRepository.HasMessage(comment.MessageId, token);

	        if (!hasMessage)
	        {
		        var isApproved = _moderationLogic.IsCommentApproved(comment.Content);

		        var moderationResult = new CommentModerationResultDTO
		        {
			        MessageId = comment.MessageId,
			        CommentId = comment.Id,
			        Status = isApproved ? ModerationStatusEnum.Approved : ModerationStatusEnum.Rejected,
			        RejectionReason = isApproved ? null : "Пост содержит нецензурную лексику",
		        };

		        var countSaved = await _commentModerationResultsRepository.SaveModerationResult(moderationResult, token);
                
                if (countSaved == 0) 
                    _logger.LogInformation("Сообщение {MessageId} уже было обработано", comment.MessageId);
	        }
        }
    }
}
