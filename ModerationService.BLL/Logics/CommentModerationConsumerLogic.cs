using Confluent.Kafka;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.DTO;
using Shared.Contracts.DTO;
using Shared.Contracts.Enum;
using System.Text.Json;

namespace ModerationService.BLL.Logics
{
    public class CommentModerationConsumerLogic(
        ICommentModerationResultsRepository commentModerationResultsRepository,
        IModerationLogic moderationLogic
    ) : ICommentModerationConsumerLogic
    {
        private readonly ICommentModerationResultsRepository _commentModerationResultsRepository = commentModerationResultsRepository;
        private readonly IModerationLogic _moderationLogic = moderationLogic;

        public async Task CommentModerate(ConsumeResult<string, string> consumeResult, CancellationToken token = default)
        {
	        var comment = JsonSerializer.Deserialize<CommentSubmittedForModeration>(consumeResult.Message.Value) 
	                      ?? throw new InvalidOperationException("Сообщение из Kafka пустое");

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

		        await _commentModerationResultsRepository.SaveModerationResult(moderationResult, token);
	        }
        }
    }
}
