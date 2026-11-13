using System.Data;

namespace ModerationService.BLL.Interfaces
{
	/// <summary>
	/// Unit of Work для управления транзакциями и координации работы репозиториев
	/// </summary>
	public interface IUnitOfWork : IAsyncDisposable
	{
		/// <summary>
		/// Транзакция
		/// </summary>
		IDbTransaction? Transaction { get; }
        
        /// <summary>
        /// Соединение с бд
        /// </summary>
        IDbConnection? Connection { get; }

		/// <summary>
		/// Начинает транзакцию
		/// </summary>
		/// <param name="token">Токен отмены</param>
		Task BeginTransactionAsync(CancellationToken token = default);

		/// <summary>
		/// Фиксирует текущую транзакцию
		/// </summary>
		/// <param name="token">Токен отмены</param>
		Task CommitAsync(CancellationToken token = default);

		/// <summary>
		/// Откатывает транзакцию
		/// </summary>
		/// <param name="token">Токен отмены</param>
		Task RollbackAsync(CancellationToken token = default);
	}
}
