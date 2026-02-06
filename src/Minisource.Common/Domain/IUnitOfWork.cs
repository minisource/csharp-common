namespace Minisource.Common.Domain;

/// <summary>
/// Unit of Work pattern interface.
/// Coordinates the work of multiple repositories and ensures atomic commits.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Saves all changes made in this unit of work to the database.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of entities affected</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Transaction object that must be committed or rolled back</returns>
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Database transaction interface.
/// </summary>
public interface ITransaction : IAsyncDisposable, IDisposable
{
    /// <summary>Transaction identifier</summary>
    Guid TransactionId { get; }

    /// <summary>Commits the transaction</summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>Rolls back the transaction</summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
