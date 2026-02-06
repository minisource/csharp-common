namespace Minisource.Common.Locking;

/// <summary>
/// Distributed lock interface for preventing race conditions across services.
/// </summary>
public interface IDistributedLock : IAsyncDisposable
{
    /// <summary>The resource being locked</summary>
    string Resource { get; }

    /// <summary>Whether the lock was successfully acquired</summary>
    bool IsAcquired { get; }

    /// <summary>Extends the lock expiration time</summary>
    Task<bool> ExtendAsync(TimeSpan extension);

    /// <summary>Releases the lock</summary>
    Task ReleaseAsync();
}

/// <summary>
/// Service for acquiring distributed locks.
/// Implementations may use Redis (RedLock), database, or other mechanisms.
/// </summary>
public interface IDistributedLockService
{
    /// <summary>
    /// Attempts to acquire a distributed lock.
    /// </summary>
    /// <param name="resource">The resource identifier to lock</param>
    /// <param name="expiry">How long the lock should be held</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Lock object (check IsAcquired to see if lock was obtained)</returns>
    Task<IDistributedLock> AcquireAsync(
        string resource,
        TimeSpan expiry,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to acquire a distributed lock with retry.
    /// </summary>
    /// <param name="resource">The resource identifier to lock</param>
    /// <param name="expiry">How long the lock should be held</param>
    /// <param name="wait">How long to wait for the lock</param>
    /// <param name="retry">How often to retry acquiring the lock</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Lock object (check IsAcquired to see if lock was obtained)</returns>
    Task<IDistributedLock> AcquireAsync(
        string resource,
        TimeSpan expiry,
        TimeSpan wait,
        TimeSpan retry,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Extension methods for distributed locking.
/// </summary>
public static class DistributedLockExtensions
{
    /// <summary>
    /// Executes an action within a distributed lock.
    /// </summary>
    /// <typeparam name="T">Return type</typeparam>
    /// <param name="lockService">Lock service</param>
    /// <param name="resource">Resource to lock</param>
    /// <param name="action">Action to execute while holding the lock</param>
    /// <param name="expiry">Lock expiration time</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result of the action</returns>
    /// <exception cref="LockNotAcquiredException">If the lock could not be acquired</exception>
    public static async Task<T> WithLockAsync<T>(
        this IDistributedLockService lockService,
        string resource,
        Func<Task<T>> action,
        TimeSpan? expiry = null,
        CancellationToken cancellationToken = default)
    {
        await using var lockObj = await lockService.AcquireAsync(
            resource,
            expiry ?? TimeSpan.FromSeconds(30),
            cancellationToken);

        if (!lockObj.IsAcquired)
        {
            throw new LockNotAcquiredException(resource);
        }

        return await action();
    }

    /// <summary>
    /// Executes an action within a distributed lock.
    /// </summary>
    public static async Task WithLockAsync(
        this IDistributedLockService lockService,
        string resource,
        Func<Task> action,
        TimeSpan? expiry = null,
        CancellationToken cancellationToken = default)
    {
        await lockService.WithLockAsync(resource, async () =>
        {
            await action();
            return true;
        }, expiry, cancellationToken);
    }
}

/// <summary>
/// Exception thrown when a distributed lock cannot be acquired.
/// </summary>
public class LockNotAcquiredException : Exception
{
    public string Resource { get; }

    public LockNotAcquiredException(string resource)
        : base($"Could not acquire lock for resource: {resource}")
    {
        Resource = resource;
    }
}
