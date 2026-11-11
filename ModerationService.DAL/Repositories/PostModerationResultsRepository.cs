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
	/// <param name="dbContext">Контекст базы данных</param>
	/// <param name="unitOfWork">Unit of Work для предоставления соедниенения с бд и управления транзакциями</param>
	public class PostModerationResultsRepository(ConnectionProvider dbContext, IUnitOfWork unitOfWork) : IPostModerationResultsRepository
	{
		private readonly ConnectionProvider _dbContext = dbContext;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private const int BatchSize = 50;

		public async Task<List<PostModerationResultDTO>> GetModerationResultsBatch(CancellationToken token = default)
		{
			const string sql = @"
				select 
					id, 
					post_pending_id, 
					status, 
					rejection_reason, 
					date_moderate 
				from post_moderation_results
				where message_status = @pending
				limit @batch_size";

			await using var connection = _dbContext.CreateConnection();

			return (await connection.QueryAsync<PostModerationResultDTO>(new CommandDefinition(
				sql, 
				new { failed = MessageStatusEnum.Pending, batch_size = BatchSize}, 
				cancellationToken: token))).AsList();
		}

		public async Task SaveModerationResult(PostModerationResultDTO postSubmitted, CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
			const string sql = @"
				insert into post_moderation_results (post_pending_id, status, rejection_reason) 
				values (@post_pending_id, @status, @rejection_reason)";

			await connection.ExecuteAsync(new CommandDefinition(
				sql, 
				new
				{
					post_pending_id = postSubmitted.PostPendingId, 
					status = postSubmitted.Status, 
					rejection_reason = postSubmitted.RejectionReason
				}, 
                transaction: _unitOfWork.Transaction,
				cancellationToken: token));
		}

		public async Task<IReadOnlyCollection<int>> DeleteModerationResults(IReadOnlyCollection<int> moderationResultIds,  CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
			const string sql = @"
				delete from post_moderation_results
				where id = any(@id)
				returning id";

			return (await connection.QueryAsync<int>(new CommandDefinition(
				sql, 
				new { id = moderationResultIds.ToList() }, 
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
					message_status = case when retry_count + 1 >= @max_retries then @failed else status end
				where id = @id";

            await connection.ExecuteAsync(new CommandDefinition(
	            sql,
	            new { max_retries = maxRetries, failed = MessageStatusEnum.Failed, id = moderationResultId },
	            transaction: _unitOfWork.Transaction,
	            cancellationToken: token));
		}
	}
}
