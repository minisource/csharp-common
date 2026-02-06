namespace Minisource.Common.Response;

/// <summary>
/// Standard result codes matching go-common patterns.
/// Provides consistent error categorization across all microservices.
/// </summary>
public enum ResultCode
{
    /// <summary>Operation completed successfully</summary>
    Success = 0,

    /// <summary>Input validation failed</summary>
    ValidationError = 40001,

    /// <summary>Authentication failed or token invalid</summary>
    AuthError = 40101,

    /// <summary>Access forbidden - insufficient permissions</summary>
    ForbiddenError = 40301,

    /// <summary>Resource not found</summary>
    NotFoundError = 40401,

    /// <summary>Resource conflict (duplicate, already exists)</summary>
    ConflictError = 40901,

    /// <summary>Rate limit exceeded</summary>
    RateLimitError = 42901,

    /// <summary>Business logic error</summary>
    BusinessError = 42201,

    /// <summary>Payment processing error</summary>
    PaymentError = 42202,

    /// <summary>Wallet/Credit operation error</summary>
    WalletError = 42203,

    /// <summary>External service error</summary>
    ExternalServiceError = 50201,

    /// <summary>Internal server error</summary>
    InternalError = 50001,

    /// <summary>Service unavailable</summary>
    ServiceUnavailable = 50301
}
