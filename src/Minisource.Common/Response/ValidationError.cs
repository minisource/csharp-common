using System.Text.Json.Serialization;

namespace Minisource.Common.Response;

/// <summary>
/// Represents a field-level validation error.
/// Matches go-common validation.ValidationError structure.
/// </summary>
public sealed record ValidationError
{
    /// <summary>The field name that failed validation</summary>
    [JsonPropertyName("field")]
    public required string Field { get; init; }

    /// <summary>The validation error message</summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>The validation tag/rule that failed (e.g., "required", "min", "max")</summary>
    [JsonPropertyName("tag")]
    public string? Tag { get; init; }

    /// <summary>The actual value that failed validation</summary>
    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? Value { get; init; }
}
