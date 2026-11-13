namespace ModerationService.Options
{
    /// <summary>
    /// Настройки фонового сервиса отправки результатов модерации комментариев в очередь
    /// </summary>
	public class CommentModerationResultsPublisherOptions
	{
		/// <summary>
		/// Имя секции в appsettings.json
		/// </summary>
		public const string SectionName = "CommentModerationResultsPublisher";
        
        /// <summary>
        /// Задержка перед следующей итерацией при пустой очереди или ошибке в секундах
        /// </summary>
        public int DelaySeconds { get; set; } = 5;
	}
}