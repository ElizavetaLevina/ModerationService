using Shared.Contracts.Enum;

namespace ModerationService.Common.DTO
{
	/// <summary>
	/// DTO для передачи данных о результате модерации постов
	/// </summary>
	public class PostModerationResultDTO
    {
		/// <summary>
		/// Уникальный идентификатор
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// Идентификатор поста на модерации
		/// </summary>
		public int PostPendingId { get; set; }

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
		public DateTime DateModerate { get; set; } = DateTime.Now;
    }
}
