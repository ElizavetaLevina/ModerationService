using Dapper;
using ModerationService.BLL.Interfaces;
using ModerationService.DAL.Data;
using Shared.Contracts.Enum;

namespace ModerationService.DAL.Repositories
{
	public class PostProcessedMessageRepository(ConnectionProvider connectionProvider, IUnitOfWork unitOfWork) : IPostProcessedMessageRepository
	{
        private readonly ConnectionProvider _connectionProvider = connectionProvider;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        
		public async Task<int> AddMessage(Guid messageId, CancellationToken token = default)
		{
			var connection = _unitOfWork.Connection ?? throw new InvalidOperationException("Соединение не инициализировано");
			const string sql = @"
				insert into processed_messages (message_id, processed_at)
				values(@message_id, @processed_at)
				on conflict (message_id) do nothing";
            
			return await connection.ExecuteAsync(new CommandDefinition(sql,
				new { message_id = messageId, processed_at = DateTime.UtcNow }, transaction: _unitOfWork.Transaction, cancellationToken: token));
		}

		public async Task<bool> HasMessage(Guid messageId, CancellationToken token = default)
		{
			const string sql = @"
				select exists(
					select 1 from processed_messages
					where message_id = @message_id)";

			await using var connection = _connectionProvider.CreateConnection();
            
			return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(sql, new { message_id = messageId },
				cancellationToken: token));
		}

		public async Task DeleteMessages(DateTime deleteBefore, CancellationToken token = default)
		{
			const string sql = @"
				delete from processed_messages
				where processed_at < @delete_before";

			await using var connection = _connectionProvider.CreateConnection();
			await connection.ExecuteAsync(new CommandDefinition(
				sql, 
				new
				{
					delete_before = deleteBefore
				}, 
				cancellationToken: token));
		}
	}
}