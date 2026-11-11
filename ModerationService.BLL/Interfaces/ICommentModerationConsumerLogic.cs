using Confluent.Kafka;

namespace ModerationService.BLL.Interfaces
{
	public interface ICommentModerationConsumerLogic
	{
        /// <summary>
        /// Модерация комментария, полученного из Kafka
        /// </summary>
        /// <param name="consumeResult">Данные из Kafka</param>
        /// <param name="token">Токен отмены</param>
        /// <returns>Задача модерации</returns>
		Task CommentModerate(ConsumeResult<string,string> consumeResult, CancellationToken token = default);
	}
}