using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Minisource.Common.Auth;

/// <summary>
/// Token introspection service that calls the auth service to validate tokens.
/// Implements caching for performance.
/// </summary>
public class TokenIntrospectionService : ITokenIntrospectionService
{
    private readonly HttpClient _httpClient;
    private readonly OAuthIntrospectionOptions _options;
    private readonly IMemoryCache _cache;
    private readonly ILogger<TokenIntrospectionService> _logger;

    public TokenIntrospectionService(
        HttpClient httpClient,
        IOptions<OAuthIntrospectionOptions> options,
        IMemoryCache cache,
        ILogger<TokenIntrospectionService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _cache = cache;
        _logger = logger;

        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
    }

    public async Task<TokenIntrospectionResult?> IntrospectAsync(string token, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            _logger.LogDebug("Empty token provided for introspection");
            return null;
        }

        // Check cache first
        var cacheKey = $"token_introspection:{ComputeTokenHash(token)}";
        if (_cache.TryGetValue(cacheKey, out TokenIntrospectionResult? cachedResult))
        {
            _logger.LogDebug("Token introspection cache hit");
            return cachedResult;
        }

        try
        {
            var request = new TokenIntrospectionRequest
            {
                Token = token,
                ClientId = _options.ClientId,
                ClientSecret = _options.ClientSecret
            };

            var response = await _httpClient.PostAsJsonAsync(
                _options.IntrospectionUrl,
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Token introspection failed with status {StatusCode}", response.StatusCode);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<TokenIntrospectionResult>(cancellationToken: cancellationToken);

            if (result is null)
            {
                _logger.LogWarning("Token introspection returned null result");
                return null;
            }

            // Cache the result
            if (result.Active && _options.CacheSeconds > 0)
            {
                var cacheExpiry = TimeSpan.FromSeconds(_options.CacheSeconds);

                // If token has expiry, use shorter of cache time or token expiry
                if (result.ExpiresAt.HasValue)
                {
                    var tokenExpiry = DateTimeOffset.FromUnixTimeSeconds(result.ExpiresAt.Value) - DateTimeOffset.UtcNow;
                    if (tokenExpiry > TimeSpan.Zero && tokenExpiry < cacheExpiry)
                    {
                        cacheExpiry = tokenExpiry;
                    }
                }

                _cache.Set(cacheKey, result, cacheExpiry);
            }

            return result;
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("Token introspection request timed out");
            return null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Token introspection request failed");
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse token introspection response");
            return null;
        }
    }

    public async Task<TokenIntrospectionResult?> ValidateAsync(
        string token,
        string[]? requiredScopes = null,
        CancellationToken cancellationToken = default)
    {
        var result = await IntrospectAsync(token, cancellationToken);

        if (result is null || !result.Active)
        {
            _logger.LogDebug("Token validation failed: token is not active");
            return null;
        }

        if (requiredScopes is { Length: > 0 })
        {
            if (!result.HasAllScopes(requiredScopes))
            {
                _logger.LogDebug("Token validation failed: missing required scopes {RequiredScopes}", string.Join(", ", requiredScopes));
                return null;
            }
        }

        return result;
    }

    private static string ComputeTokenHash(string token)
    {
        // Simple hash for cache key - not for security, just for key uniqueness
        var hash = 0;
        foreach (var c in token)
        {
            hash = (hash * 31) + c;
        }
        return hash.ToString("X8");
    }
}
