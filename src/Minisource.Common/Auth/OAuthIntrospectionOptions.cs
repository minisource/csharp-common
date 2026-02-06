namespace Minisource.Common.Auth;

/// <summary>
/// Configuration for OAuth token introspection.
/// </summary>
public class OAuthIntrospectionOptions
{
    public const string SectionName = "Auth";

    /// <summary>Whether authentication is enabled</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>URL of the auth service (e.g., http://auth:5001)</summary>
    public string AuthServiceUrl { get; set; } = string.Empty;

    /// <summary>OAuth introspection endpoint path</summary>
    public string IntrospectionPath { get; set; } = "/api/v1/oauth/introspect";

    /// <summary>Client ID for this service</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Client secret for this service</summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>Timeout for introspection requests in seconds</summary>
    public int TimeoutSeconds { get; set; } = 5;

    /// <summary>Cache duration for token introspection results in seconds</summary>
    public int CacheSeconds { get; set; } = 60;

    /// <summary>Paths to skip authentication (e.g., /health, /ready)</summary>
    public string[] SkipPaths { get; set; } = ["/health", "/ready", "/metrics"];

    /// <summary>Full introspection URL</summary>
    public string IntrospectionUrl => $"{AuthServiceUrl.TrimEnd('/')}{IntrospectionPath}";
}
