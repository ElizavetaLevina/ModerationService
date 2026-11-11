using ModerationService.Common.DTO;

namespace ModerationService.BLL.Interfaces
{
	public interface ICommentModerationResultsRepository
	{
		/// <summary>
		/// Получение списка результатов модераций
		/// </summary>
		/// <param name="token">Токен отмены</param>
		/// <returns>Список результатов</returns>
		Task<List<CommentModerationResultDTO>> GetModerationResultsBatch(CancellationToken token = default);
        
        /// <summary>
        /// Проверка, обработано ли сообщение
        /// </summary>
        /// <param name="messageId">Идентификатор сообщения</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Результат проверки</returns>
        Task<bool> HasMessage(Guid messageId, CancellationToken token = default);

		/// <summary>
		/// Сохранение результата модерации
		/// </summary>
		/// <param name="postSubmitted">Отмодерированный пост</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Задача сохранения</returns>
		Task SaveModerationResult(CommentModerationResultDTO postSubmitted, CancellationToken token = default);

        /// <summary>
        /// Обновляет статус сообщения на отправлен
        /// </summary>
        /// <param name="messageIds">Идентификаторы сообщений</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Список идентификаторов, которые были обновлены</returns>
		Task<IReadOnlyCollection<Guid>> UpdateMessageStatusToSent(IReadOnlyCollection<Guid> messageIds,
			CancellationToken token = default);

		/// <summary>
		/// Удаление результатов модерации, которые старше указанной даты
		/// </summary>
		/// <param name="deleteBefore">Дата, до которой записи считаются устаревшими</param>
		/// <param name="token">Токен отмены</param>
		/// <returns>Количество удалённых записей</returns>
		Task<int> DeleteModerationResults(DateTimeOffset deleteBefore, CancellationToken token = default);

        /// <summary>
        /// Увеличивает счетчик попыток отправления результата модерации
        /// </summary>
        /// <param name="moderationResultId">Идентификаторы результата модерации</param>
        /// <param name="maxRetries">Максимальное количество повторов</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача инкремента</returns>
		Task IncrementRetryCount(int moderationResultId, int maxRetries = 5, CancellationToken token = default);
	}
}