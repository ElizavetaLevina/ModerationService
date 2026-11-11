using Dapper;
using ModerationService.BLL.Interfaces;
using ModerationService.Common.DTO;
using ModerationService.DAL.Data;
using Shared.Contracts.Enum;

namespace ModerationService.DAL.Repositories
{
	public class CommentModerationResultsRepository(ConnectionProvider connectionProvider, IUnitOfWork unitOfWork) : ICommentModerationResultsRepository
	{
        private readonly ConnectionProvider _connectionProvider = connectionProvider;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private const int BatchSize = 50;
        
		public async Task<List<CommentModerationResultDTO>> GetModerationResultsBatch(CancellationToken token = default)
		{
			const string sql = @"select 
					id,
					message_id
					comment_id,
					status,
					retry_count,
					rejection_reason,
					moderated_at
				from comment_moderation_results
				where status in (@approve, @reject)
				order by id
				limit @batch_size";
                
			await using var connection = _connectionProvider.CreateConnection();

			return (await connection.QueryAsync<CommentModerationResultDTO>(new CommandDefinition(
				sql,
				new
				{
					approve = ModerationStatusEnum.Approved,
					reject = ModerationStatusEnum.Rejected,
					batch_size = BatchSize
				},
				cancellationToken: token))).AsList();
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			const string sql =@"select 
				exists (
					select 1 from comment_moderation_results 
					where message_id = @message_id
				)";

			await using var connection = _connectionProvider.CreateConnection();

			return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
				sql, 
				new { message_id = messageId },
				cancellationToken: token));
		}

		public async Task SaveModerationResult(CommentModerationResultDTO comment, CancellationToken token = default)
		{
			const string sql = @"insert into comment_moderation_results (message_id, comment_id, status, rejection_reason)
				values (@message_id, @comment_id, @status, @rejection_reason)";

			await using var connection = _connectionProvider.CreateConnection();

			await connection.ExecuteAsync(new CommandDefinition(
				sql,
				new
				{
					message_id = comment.MessageId,
					comment_id = comment.CommentId,
					status = comment.Status,
					rejection_reason = comment.RejectionReason
				},
				cancellationToken: token));
		}

		public async Task<IReadOnlyCollection<Guid>> UpdateMessageStatusToSent(IReadOnlyCollection<Guid> messageIds,
			CancellationToken token = default)
		{
            var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");

            const string sql = @"update comment_moderation_results
				set message_status = @sent
				where message_id = any(@message_ids)
				returning message_id";

            return (await connection.QueryAsync<Guid>(new CommandDefinition(
	            sql,
	            new { sent = MessageStatusEnum.Sent, message_ids = messageIds.ToList() },
	            cancellationToken: token,
	            transaction: _unitOfWork.Transaction))).AsList();
		}

		public async Task<int> DeleteModerationResults(DateTimeOffset deleteBefore, CancellationToken token = default)
		{
			const string sql = @"delete from comment_moderation_results
				where moderated_at < @delete_before";

			await using var connection = _connectionProvider.CreateConnection();

			return await connection.ExecuteAsync(new CommandDefinition(
				sql, 
				new { delete_before = deleteBefore },
				cancellationToken: token));
		}

		public async Task IncrementRetryCount(int moderationResultId, int maxRetries = 5, CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");

			const string sql = @"update comment_moderation_results 
				set 
					retry_count = retry_count + 1, 
					message_status = case when retry_count + 1 >= @max_retries then @failed else status end
				where id = @id";

			await connection.ExecuteAsync(new CommandDefinition(
				sql,
				new { max_retries = maxRetries, failed = MessageStatusEnum.Failed, id = moderationResultId },
				cancellationToken: token,
				transaction: _unitOfWork.Transaction));
		}
	}
}