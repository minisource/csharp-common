using System.Text.Json.Serialization;

namespace Minisource.Common.Auth;

/// <summary>
/// Response from OAuth token introspection endpoint.
/// Matches go-common IntrospectionResponse structure.
/// </summary>
public sealed class TokenIntrospectionResult
{
    /// <summary>Whether the token is active</summary>
    [JsonPropertyName("active")]
    public bool Active { get; set; }

    /// <summary>Client ID that requested the token</summary>
    [JsonPropertyName("client_id")]
    public string? ClientId { get; set; }

    /// <summary>Token type (e.g., "Bearer")</summary>
    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    /// <summary>Space-separated scope string</summary>
    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    /// <summary>Array of scopes</summary>
    [JsonPropertyName("scopes")]
    public string[]? Scopes { get; set; }

    /// <summary>Token expiration time (Unix timestamp)</summary>
    [JsonPropertyName("exp")]
    public long? ExpiresAt { get; set; }

    /// <summary>Token issued at time (Unix timestamp)</summary>
    [JsonPropertyName("iat")]
    public long? IssuedAt { get; set; }

    /// <summary>Subject (user ID or service ID)</summary>
    [JsonPropertyName("sub")]
    public string? Subject { get; set; }

    /// <summary>Audience</summary>
    [JsonPropertyName("aud")]
    public string? Audience { get; set; }

    /// <summary>Issuer</summary>
    [JsonPropertyName("iss")]
    public string? Issuer { get; set; }

    /// <summary>Tenant ID for multi-tenant systems</summary>
    [JsonPropertyName("tenant_id")]
    public string? TenantId { get; set; }

    /// <summary>User ID (if user token)</summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

    /// <summary>Additional claims/data</summary>
    [JsonPropertyName("extra")]
    public Dictionary<string, object>? Extra { get; set; }

    /// <summary>Gets all scopes as an array</summary>
    public string[] GetScopes()
    {
        if (Scopes is { Length: > 0 })
            return Scopes;

        if (!string.IsNullOrWhiteSpace(Scope))
            return Scope.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return [];
    }

    /// <summary>Checks if the token has a specific scope</summary>
    public bool HasScope(string scope)
    {
        var scopes = GetScopes();
        return scopes.Contains(scope) || scopes.Contains("*");
    }

    /// <summary>Checks if the token has all specified scopes</summary>
    public bool HasAllScopes(params string[] requiredScopes)
    {
        var scopes = GetScopes();
        if (scopes.Contains("*")) return true;
        return requiredScopes.All(s => scopes.Contains(s));
    }

    /// <summary>Checks if the token has any of the specified scopes</summary>
    public bool HasAnyScope(params string[] requiredScopes)
    {
        var scopes = GetScopes();
        if (scopes.Contains("*")) return true;
        return requiredScopes.Any(s => scopes.Contains(s));
    }
}

/// <summary>
/// Request to introspect a token.
/// </summary>
public sealed class TokenIntrospectionRequest
{
    [JsonPropertyName("token")]
    public required string Token { get; set; }

    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    [JsonPropertyName("client_secret")]
    public required string ClientSecret { get; set; }
}
