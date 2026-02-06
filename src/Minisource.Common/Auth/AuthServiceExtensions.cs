using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace Minisource.Common.Auth;

/// <summary>
/// Extension methods for registering OAuth introspection services.
/// </summary>
public static class AuthServiceExtensions
{
    /// <summary>
    /// Adds OAuth token introspection services to the service collection.
    /// </summary>
    public static IServiceCollection AddOAuthIntrospection(
        this IServiceCollection services,
        Action<OAuthIntrospectionOptions> configureOptions)
    {
        services.Configure(configureOptions);

        services.AddMemoryCache();

        services.AddHttpClient<ITokenIntrospectionService, TokenIntrospectionService>((sp, client) =>
        {
            // HttpClient is configured via the service
        });

        return services;
    }

    /// <summary>
    /// Adds OAuth token introspection services using configuration section.
    /// </summary>
    public static IServiceCollection AddOAuthIntrospection(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        services.Configure<OAuthIntrospectionOptions>(
            configuration.GetSection(OAuthIntrospectionOptions.SectionName));

        services.AddMemoryCache();

        services.AddHttpClient<ITokenIntrospectionService, TokenIntrospectionService>();

        return services;
    }
}
