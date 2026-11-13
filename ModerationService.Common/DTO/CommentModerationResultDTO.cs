using Shared.Contracts.Enum;

namespace ModerationService.Common.DTO
{
    /// <summary>
	/// DTO для передачи данных о результате модерации комментариев
	/// </summary>
	public class CommentModerationResultDTO
	{
        /// <summary>
		/// Уникальный идентификатор
		/// </summary>
		public int Id { get; set; }
        
        /// <summary>
        /// Идентификатор сообщения
        /// </summary>
        public Guid MessageId { get; set; }
        
        /// <summary>
        /// Идентификатор комментария на модерации
        /// </summary>
        public int CommentId { get; set; }
        
        /// <summary>
        /// Статус модерации
        /// </summary>
        public ModerationStatusEnum Status { get; set; }
        
        /// <summary>
        /// Причина отклонения
        /// </summary>
		public string? RejectionReason { get; set; } = null;
        
        /// <summary>
        /// Дата завершения модерации
        /// </summary>
        public DateTime ModeratedAt { get; set; }
	}
}