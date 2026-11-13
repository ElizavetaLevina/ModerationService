using ModerationService.Common.DTO;
using Shared.Contracts.DTO;

namespace ModerationService.Common.Mappings
{
    public static class ModerationMappingExtensions
    {
        public static PostModeratedEvent ToPostModeratedEvent(this PostModerationResultDTO dto) => new()
		{
			PendingId = dto.PostPendingId,
			RejectionReason = dto.RejectionReason,
			Status = dto.Status,
		};

        public static CommentModeratedEvent ToCommentModeratedEvent(this CommentModerationResultDTO dto) => new()
        {
			MessageId = dto.MessageId,
			CommentId = dto.CommentId,
			Status = dto.Status,
			RejectionReason = dto.RejectionReason,
			ModeratedAt = dto.ModeratedAt,
		};
    }
}
