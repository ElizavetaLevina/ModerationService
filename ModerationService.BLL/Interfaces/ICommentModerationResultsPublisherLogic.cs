namespace ModerationService.BLL.Interfaces
{
	public interface ICommentModerationResultsPublisherLogic
	{
        /// <summary>
        /// Отправка результатов модерации комментариев
        /// </summary>
        /// <param name="topic">Название топика</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Количество отправленных результатов модерации</returns>
		Task<int> PublishCommentModerationResults(string topic, CancellationToken token = default);
	}
}