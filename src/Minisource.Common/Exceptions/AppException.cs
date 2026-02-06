using Minisource.Common.Response;

namespace Minisource.Common.Exceptions;

/// <summary>
/// Base exception for all application exceptions.
/// Provides structured error information for API responses.
/// </summary>
public abstract class AppException : Exception
{
    /// <summary>The result code for the error type</summary>
    public ResultCode ResultCode { get; }

    /// <summary>Additional error details for debugging</summary>
    public object? Details { get; }

    /// <summary>HTTP status code to return</summary>
    public abstract int HttpStatusCode { get; }

    protected AppException(ResultCode resultCode, string message, object? details = null, Exception? innerException = null)
        : base(message, innerException)
    {
        ResultCode = resultCode;
        Details = details;
    }

    /// <summary>
    /// Converts the exception to a BaseResponse for API output.
    /// </summary>
    /// <param name="includeDetails">Whether to include error details (typically false in production)</param>
    public virtual BaseResponse ToResponse(bool includeDetails = false)
    {
        return BaseResponse.Fail(ResultCode, Message, includeDetails ? Details : null);
    }
}

/// <summary>
/// Exception for validation errors (HTTP 400).
/// </summary>
public class ValidationException : AppException
{
    public override int HttpStatusCode => 400;

    public IReadOnlyList<ValidationError> ValidationErrors { get; }

    public ValidationException(string message, IReadOnlyList<ValidationError>? errors = null)
        : base(ResultCode.ValidationError, message)
    {
        ValidationErrors = errors ?? [];
    }

    public ValidationException(string field, string errorMessage)
        : base(ResultCode.ValidationError, errorMessage)
    {
        ValidationErrors = [new ValidationError { Field = field, Message = errorMessage }];
    }

    public override BaseResponse ToResponse(bool includeDetails = false)
    {
        return BaseResponse.ValidationFailed(ValidationErrors, Message);
    }
}

/// <summary>
/// Exception for not found resources (HTTP 404).
/// </summary>
public class NotFoundException : AppException
{
    public override int HttpStatusCode => 404;

    public string? ResourceType { get; }
    public object? ResourceId { get; }

    public NotFoundException(string message)
        : base(ResultCode.NotFoundError, message)
    {
    }

    public NotFoundException(string resourceType, object resourceId)
        : base(ResultCode.NotFoundError, $"{resourceType} with ID '{resourceId}' was not found")
    {
        ResourceType = resourceType;
        ResourceId = resourceId;
    }
}

/// <summary>
/// Exception for authentication failures (HTTP 401).
/// </summary>
public class UnauthorizedException : AppException
{
    public override int HttpStatusCode => 401;

    public UnauthorizedException(string message = "Unauthorized")
        : base(ResultCode.AuthError, message)
    {
    }
}

/// <summary>
/// Exception for authorization failures (HTTP 403).
/// </summary>
public class ForbiddenException : AppException
{
    public override int HttpStatusCode => 403;

    public string? RequiredPermission { get; }

    public ForbiddenException(string message = "Access forbidden")
        : base(ResultCode.ForbiddenError, message)
    {
    }

    public ForbiddenException(string requiredPermission, string message)
        : base(ResultCode.ForbiddenError, message)
    {
        RequiredPermission = requiredPermission;
    }
}

/// <summary>
/// Exception for resource conflicts (HTTP 409).
/// </summary>
public class ConflictException : AppException
{
    public override int HttpStatusCode => 409;

    public ConflictException(string message)
        : base(ResultCode.ConflictError, message)
    {
    }
}

/// <summary>
/// Exception for business logic errors (HTTP 422).
/// </summary>
public class BusinessException : AppException
{
    public override int HttpStatusCode => 422;

    public string? ErrorCode { get; }

    public BusinessException(string message, string? errorCode = null, object? details = null)
        : base(ResultCode.BusinessError, message, details)
    {
        ErrorCode = errorCode;
    }
}

/// <summary>
/// Exception for payment-specific errors (HTTP 422).
/// </summary>
public class PaymentException : AppException
{
    public override int HttpStatusCode => 422;

    public string? PaymentId { get; }
    public string? Gateway { get; }

    public PaymentException(string message, string? paymentId = null, string? gateway = null, object? details = null)
        : base(ResultCode.PaymentError, message, details)
    {
        PaymentId = paymentId;
        Gateway = gateway;
    }
}

/// <summary>
/// Exception for wallet/credit errors (HTTP 422).
/// </summary>
public class WalletException : AppException
{
    public override int HttpStatusCode => 422;

    public string? UserId { get; }
    public decimal? RequestedAmount { get; }
    public decimal? AvailableBalance { get; }

    public WalletException(string message, string? userId = null, decimal? requestedAmount = null, decimal? availableBalance = null)
        : base(ResultCode.WalletError, message)
    {
        UserId = userId;
        RequestedAmount = requestedAmount;
        AvailableBalance = availableBalance;
    }
}

/// <summary>
/// Exception for rate limiting (HTTP 429).
/// </summary>
public class RateLimitException : AppException
{
    public override int HttpStatusCode => 429;

    public TimeSpan? RetryAfter { get; }

    public RateLimitException(string message = "Rate limit exceeded", TimeSpan? retryAfter = null)
        : base(ResultCode.RateLimitError, message)
    {
        RetryAfter = retryAfter;
    }
}

/// <summary>
/// Exception for external service failures (HTTP 502).
/// </summary>
public class ExternalServiceException : AppException
{
    public override int HttpStatusCode => 502;

    public string? ServiceName { get; }

    public ExternalServiceException(string serviceName, string message, object? details = null, Exception? innerException = null)
        : base(ResultCode.ExternalServiceError, message, details, innerException)
    {
        ServiceName = serviceName;
    }
}
