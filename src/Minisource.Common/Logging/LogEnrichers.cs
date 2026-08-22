using Microsoft.Extensions.Logging;

namespace Minisource.Common.Logging;

/// <summary>
/// Structured logging enrichers that add standard context fields to every log entry.
/// Use with ILogger.BeginScope to add context to all logs within a request scope.
/// </summary>
public static class LogEnrichers
{
    /// <summary>
    /// Creates a logging scope with tenant/user/request context.
    /// </summary>
    public static IDisposable? BeginRequestScope(
        this ILogger logger,
        string? requestId = null,
        string? correlationId = null,
        Guid? tenantId = null,
        Guid? userId = null,
        string? applicationCode = null)
    {
        var state = new Dictionary<string, object?>();
        if (requestId != null) state["request_id"] = requestId;
        if (correlationId != null) state["correlation_id"] = correlationId;
        if (tenantId.HasValue) state["tenant_id"] = tenantId.Value;
        if (userId.HasValue) state["user_id"] = userId.Value;
        if (applicationCode != null) state["application_code"] = applicationCode;

        return state.Count > 0 ? logger.BeginScope(state) : null;
    }
}

/// <summary>
/// Standard log field names used across services.
/// </summary>
public static class LogFields
{
    public const string RequestId = "request_id";
    public const string CorrelationId = "correlation_id";
    public const string TenantId = "tenant_id";
    public const string UserId = "user_id";
    public const string ApplicationCode = "application_code";

    // Payment-specific (kept here since they're part of the standard log format)
    public const string PaymentIntentId = "payment_intent_id";
    public const string PaymentTransactionId = "payment_transaction_id";
    public const string WalletId = "wallet_id";
    public const string GatewayProviderCode = "gateway_provider";
}
