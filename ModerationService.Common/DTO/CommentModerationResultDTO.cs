using Shared.Contracts.Enum;
using System.ComponentModel.DataAnnotations.Schema;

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
		[Column("id")]
		public int Id { get; set; }
        
        /// <summary>
        /// Идентификатор сообщения
        /// </summary>
        [Column("message_id")]
        public Guid MessageId { get; set; }
        
        /// <summary>
        /// Идентификатор комментария на модерации
        /// </summary>
        [Column("comment_id")]
        public int CommentId { get; set; }
        
        /// <summary>
        /// Статус модерации
        /// </summary>
        [Column("status")]
        public ModerationStatusEnum Status { get; set; }
        
        /// <summary>
        /// Причина отклонения
        /// </summary>
        [Column("rejection_reason")]
		public string? RejectionReason { get; set; } = null;
        
        /// <summary>
        /// Дата завершения модерации
        /// </summary>
        [Column("moderated_at")]
        public DateTime ModeratedAt { get; set; }
	}
}