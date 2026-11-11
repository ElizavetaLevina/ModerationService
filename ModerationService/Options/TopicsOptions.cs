namespace ModerationService.Options
{
    /// <summary>
    /// Настройки топиков Kafka
    /// </summary>
    public class TopicsOptions
    {
        /// <summary>
        /// Имя секции в appsettings.json
        /// </summary>
        public const string SectionName = "Topics";

        /// <summary>
        /// Название топика для отправки комментариев на модерацию
        /// </summary>
        public string CommentsToModerate { get; set; } = string.Empty;

        /// <summary>
        /// Название топика для получения результатов модерации
        /// </summary>
        public string ModerationResults { get; set; } = string.Empty;
    }
}
