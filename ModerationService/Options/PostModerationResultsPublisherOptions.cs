namespace ModerationService.Options
{
    /// <summary>
    /// Настройки фонового сервиса отправки сообщений в очередь после модерации
    /// </summary>
	public class PostModerationResultsPublisherOptions
	{
		/// <summary>
		/// Имя секции в appsettings.json
		/// </summary>
		public const string SectionName = "PostModerationResultsPublisher";
        
        /// <summary>
        /// Задержка перед следующей итерацией при пустой очереди или ошибке в секундах
        /// </summary>
        public int DelaySeconds { get; set; } = 5;
	}
}