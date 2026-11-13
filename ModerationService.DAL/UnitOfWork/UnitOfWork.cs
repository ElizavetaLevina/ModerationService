using ModerationService.BLL.Interfaces;
using ModerationService.DAL.Data;
using Npgsql;
using System.Data;

namespace ModerationService.DAL.UnitOfWork
{
	/// <summary>
	/// Реализация Unit of Work для управления транзакциями
	/// </summary>
	/// <param name="connectionProvider">Провайдер соединения</param>
	public sealed class UnitOfWork(ConnectionProvider connectionProvider) : IUnitOfWork
	{
		private readonly ConnectionProvider _connectionProvider = connectionProvider;
		private NpgsqlConnection? _connection;
		private NpgsqlTransaction? _transaction;
		private bool _disposed;

		public IDbTransaction? Transaction => _transaction;

		public IDbConnection? Connection => _connection;

		public async Task BeginTransactionAsync(CancellationToken token = default)
		{
			if (_disposed)
				throw new ObjectDisposedException(nameof(UnitOfWork));

			if (_transaction != null)
				throw new InvalidOperationException("Транзакция уже открыта");

			var connection = _connection ?? _connectionProvider.CreateConnection();

			try
			{
				if (_connection == null)
					await connection.OpenAsync(token);

				_transaction = await connection.BeginTransactionAsync(token);
				_connection = connection;
			}
			catch
			{
				_transaction = null;

				await connection.DisposeAsync();
				_connection = null;

				throw;
			}
		}

		public async Task CommitAsync(CancellationToken token = default)
		{
			if (_disposed)
				throw new ObjectDisposedException(nameof(UnitOfWork));

			if (_transaction == null)
				throw new InvalidOperationException("Транзакция не начата");

			await _transaction.CommitAsync(CancellationToken.None);
			await DisposeTransactionAsync();
		}

		public async Task RollbackAsync(CancellationToken token = default)
		{
			if (_transaction == null)
				return;

			try
			{
				await _transaction.RollbackAsync(CancellationToken.None);
			}
			finally
			{
				await DisposeTransactionAsync();
			}
		}

		public async ValueTask DisposeAsync()
		{
			if (_disposed)
				return;

			_disposed = true;

			if (_transaction != null)
			{
				try
				{
					await _transaction.RollbackAsync(CancellationToken.None);
				}
				catch
				{
					// соединение уже могло быть разорвано
				}
			}

			await DisposeTransactionAsync();
			await DisposeConnectionAsync();
		}

		private async Task DisposeTransactionAsync()
		{
			if (_transaction == null)
				return;

			try
			{
				await _transaction.DisposeAsync();
			}
			catch
			{
				// не скрываем исходную ошибку commit/rollback
			}
			finally
			{
				_transaction = null;
			}
		}

		private async Task DisposeConnectionAsync()
		{
			if (_connection == null)
				return;

			try
			{
				await _connection.DisposeAsync();
			}
			catch
			{
				// не скрываем исходную ошибку завершения UoW
			}
			finally
			{
				_connection = null;
			}
		}
	}
}
