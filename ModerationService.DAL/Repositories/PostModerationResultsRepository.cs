using Dapper;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.DTO;
using ModerationService.DAL.Data;
using Shared.Contracts.Enum;

namespace ModerationService.DAL.Repositories
{
	/// <summary>
	/// Реализация репозитория для работы с результатами модерации
	/// </summary>
	/// <param name="connectionProvider">Провайдер соединения</param>
	/// <param name="unitOfWork">Unit of Work для предоставления соедниенения с бд и управления транзакциями</param>
	public class PostModerationResultsRepository(ConnectionProvider connectionProvider, IUnitOfWork unitOfWork) : IPostModerationResultsRepository
	{
		private readonly ConnectionProvider _connectionProvider = connectionProvider;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private const int BatchSize = 50;

		public async Task<List<PostModerationResultDTO>> GetModerationResultsBatch(CancellationToken token = default)
		{
			const string sql = @"
				update post_moderation_results
				set message_status = @processing
				where id in (
					select id
					from post_moderation_results
					where message_status = @pending
					order by id
					limit @batch_size
					for update skip locked
				)
				returning id, post_pending_id, status, rejection_reason, date_moderate";

			await using var connection = _connectionProvider.CreateConnection();

			return (await connection.QueryAsync<PostModerationResultDTO>(new CommandDefinition(
				sql, 
				new
				{
					processing = MessageStatusEnum.Processing, 
					pending = MessageStatusEnum.Pending, 
					batch_size = BatchSize
				}, 
				cancellationToken: token))).AsList();
		}

		public async Task SaveModerationResult(PostModerationResultDTO post, CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
			const string sql = @"
				insert into post_moderation_results (post_pending_id, status, message_status, rejection_reason) 
				values (@post_pending_id, @status, @message_status, @rejection_reason)";

			await connection.ExecuteAsync(new CommandDefinition(
				sql, 
				new
				{
					post_pending_id = post.PostPendingId, 
					status = post.Status,
                    message_status = MessageStatusEnum.Pending,
					rejection_reason = post.RejectionReason
				}, 
                transaction: _unitOfWork.Transaction,
				cancellationToken: token));
		}

		public async Task<IReadOnlyCollection<int>> DeleteModerationResults(IReadOnlyCollection<int> moderationResultIds,  CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
			const string sql = @"
				delete from post_moderation_results
				where id = any(@ids)
				returning id";

			return (await connection.QueryAsync<int>(new CommandDefinition(
				sql, 
				new { ids = moderationResultIds.ToList() }, 
                transaction: _unitOfWork.Transaction,
				cancellationToken: token))).AsList();
		}

		public async Task IncrementRetryCount(int moderationResultId, int maxRetries = 5, CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
            const string sql = @"
				update post_moderation_results 
				set 
					retry_count = retry_count + 1,
					message_status = case when retry_count + 1 >= @max_retries then @failed else message_status end
				where id = @id";

            await connection.ExecuteAsync(new CommandDefinition(
	            sql,
	            new { max_retries = maxRetries, failed = MessageStatusEnum.Failed, id = moderationResultId },
	            transaction: _unitOfWork.Transaction,
	            cancellationToken: token));
		}
	}
}
