using Minisource.Common.Response;

namespace Minisource.Common.Idempotency;

/// <summary>
/// Generic idempotency service abstraction.
/// Services can implement with various storage backends (DB, Redis, etc.).
/// </summary>
public interface IIdempotencyService
{
    /// <summary>
    /// Checks if an idempotency key has already been used.
    /// Returns the previous response if found.
    /// </summary>
    Task<IdempotencyResult<T>?> GetExistingResultAsync<T>(
        Guid tenantId, string idempotencyKey, CancellationToken ct = default);

    /// <summary>
    /// Records an idempotency key as in-progress before executing the operation.
    /// </summary>
    Task MarkInProgressAsync(
        Guid tenantId, string idempotencyKey, string operation, CancellationToken ct = default);

    /// <summary>
    /// Marks an idempotency key as completed with the result.
    /// </summary>
    Task MarkCompletedAsync<T>(
        Guid tenantId, string idempotencyKey, T result, CancellationToken ct = default);
}

/// <summary>
/// Result of an idempotency check.
/// </summary>
public sealed record IdempotencyResult<T>(
    bool IsReplay,
    T? Result,
    string Status,
    DateTime? CompletedAt = null);

/// <summary>
/// Status values for idempotency records.
/// </summary>
public static class IdempotencyStatus
{
    public const string Processing = "processing";
    public const string Completed = "completed";
    public const string Failed = "failed";
    public const string Expired = "expired";
}
