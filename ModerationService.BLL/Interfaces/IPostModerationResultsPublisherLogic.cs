namespace ModerationService.BLL.Interfaces
{
	/// <summary>
	/// Логика публикации резлуьтатов модерации
	/// </summary>
	public interface IPostModerationResultsPublisherLogic
	{
		/// <summary>
		/// Отправка результатов модерации и их удаление
		/// </summary>
		/// <param name="token">Токен отмены</param>
		/// <returns>Количество отправленных результатов модерации</returns>
		Task<int> PublishMessage(CancellationToken token = default);
	}
}
