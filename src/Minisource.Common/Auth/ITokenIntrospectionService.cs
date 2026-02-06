namespace Minisource.Common.Auth;

/// <summary>
/// Service for validating tokens via OAuth introspection.
/// </summary>
public interface ITokenIntrospectionService
{
    /// <summary>
    /// Introspects a token to validate it and get its claims.
    /// </summary>
    /// <param name="token">The bearer token to introspect</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The introspection result, or null if introspection failed</returns>
    Task<TokenIntrospectionResult?> IntrospectAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates that a token is active and has the required scopes.
    /// </summary>
    /// <param name="token">The bearer token to validate</param>
    /// <param name="requiredScopes">Required scopes (all must be present)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The introspection result if valid, null otherwise</returns>
    Task<TokenIntrospectionResult?> ValidateAsync(string token, string[]? requiredScopes = null, CancellationToken cancellationToken = default);
}
