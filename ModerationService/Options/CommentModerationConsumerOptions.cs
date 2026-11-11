namespace ModerationService.Options
{
    /// <summary>
	/// Настройки фонового сервиса получение сообщений для модерации
	/// </summary>
	public class CommentModerationConsumerOptions
	{
		/// <summary>
		/// Имя секции в appsettings.json
		/// </summary>
		public const string SectionName = "CommentModerationConsumer";
		
		/// <summary>
		/// Задержка перед следующей итерацией при пустой очереди или ошибке в секундах
		/// </summary>
		public int DelaySeconds { get; set; } = 5;
	}
}