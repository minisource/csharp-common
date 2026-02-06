using System.Text.Json.Serialization;

namespace Minisource.Common.Response;

/// <summary>
/// Base HTTP response structure matching go-common helper.BaseHttpResponse.
/// Provides consistent API response format across all microservices.
/// </summary>
public class BaseResponse
{
    /// <summary>Indicates if the operation was successful</summary>
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    /// <summary>Numeric result code for programmatic handling</summary>
    [JsonPropertyName("resultCode")]
    public ResultCode ResultCode { get; init; }

    /// <summary>Human-readable message (can be i18n translated)</summary>
    [JsonPropertyName("message")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; init; }

    /// <summary>Error details (only in development mode for internal errors)</summary>
    [JsonPropertyName("error")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Error { get; init; }

    /// <summary>Validation errors for field-level validation failures</summary>
    [JsonPropertyName("validationErrors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ValidationError>? ValidationErrors { get; init; }

    /// <summary>Trace ID for request tracking</summary>
    [JsonPropertyName("traceId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; init; }

    // Factory methods for common responses

    public static BaseResponse Ok(string? message = null) => new()
    {
        Success = true,
        ResultCode = ResultCode.Success,
        Message = message
    };

    public static BaseResponse Fail(ResultCode code, string message, object? error = null) => new()
    {
        Success = false,
        ResultCode = code,
        Message = message,
        Error = error
    };

    public static BaseResponse ValidationFailed(IReadOnlyList<ValidationError> errors, string? message = null) => new()
    {
        Success = false,
        ResultCode = ResultCode.ValidationError,
        Message = message ?? "Validation failed",
        ValidationErrors = errors
    };

    public static BaseResponse NotFound(string message = "Resource not found") => new()
    {
        Success = false,
        ResultCode = ResultCode.NotFoundError,
        Message = message
    };

    public static BaseResponse Unauthorized(string message = "Unauthorized") => new()
    {
        Success = false,
        ResultCode = ResultCode.AuthError,
        Message = message
    };

    public static BaseResponse Forbidden(string message = "Access forbidden") => new()
    {
        Success = false,
        ResultCode = ResultCode.ForbiddenError,
        Message = message
    };

    public static BaseResponse InternalError(string message = "Internal server error", object? error = null) => new()
    {
        Success = false,
        ResultCode = ResultCode.InternalError,
        Message = message,
        Error = error
    };
}

/// <summary>
/// Generic HTTP response with typed result data.
/// </summary>
/// <typeparam name="TResult">Type of the result data</typeparam>
public class BaseResponse<TResult> : BaseResponse
{
    /// <summary>The result data</summary>
    [JsonPropertyName("result")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public TResult? Result { get; init; }

    // Factory methods with data

    public static BaseResponse<TResult> Ok(TResult result, string? message = null) => new()
    {
        Success = true,
        ResultCode = ResultCode.Success,
        Message = message,
        Result = result
    };

    public static new BaseResponse<TResult> Fail(ResultCode code, string message, object? error = null) => new()
    {
        Success = false,
        ResultCode = code,
        Message = message,
        Error = error
    };

    public static new BaseResponse<TResult> NotFound(string message = "Resource not found") => new()
    {
        Success = false,
        ResultCode = ResultCode.NotFoundError,
        Message = message
    };
}
