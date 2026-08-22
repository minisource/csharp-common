namespace Minisource.Common.Tenancy;

/// <summary>
/// Tenant context abstraction for multi-tenant services.
/// Provides tenant/user/application identity from the current request.
/// </summary>
public interface ITenantContext
{
    /// <summary>Current tenant ID, or null if no tenant context</summary>
    Guid? TenantId { get; }

    /// <summary>Current authenticated user ID, or null if service account</summary>
    Guid? UserId { get; }

    /// <summary>Application code for the requesting consumer app</summary>
    string? ApplicationCode { get; }

    /// <summary>Whether the caller is a service account (not a user)</summary>
    bool IsServiceAccount { get; }

    /// <summary>Whether a tenant context is present</summary>
    bool HasTenant => TenantId.HasValue;
}

/// <summary>
/// Header constants used for multi-tenant and request tracing.
/// </summary>
public static class RequestHeaders
{
    public const string TenantId = "X-Tenant-Id";
    public const string ApplicationCode = "X-Application-Code";
    public const string IdempotencyKey = "X-Idempotency-Key";
    public const string CorrelationId = "X-Correlation-Id";
    public const string RequestId = "X-Request-Id";
}

/// <summary>
/// Standard claim types for multi-tenant JWT tokens.
/// </summary>
public static class TenantClaimTypes
{
    public const string TenantId = "tenant_id";
    public const string UserId = "sub";
    public const string ApplicationCode = "application_code";
    public const string Scopes = "scope";
    public const string Permissions = "permission";
    public const string ClientId = "client_id";
}
