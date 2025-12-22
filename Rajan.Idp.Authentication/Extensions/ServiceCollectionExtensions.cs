#if NET8_0_OR_GREATER
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;
using Rajan.Idp.Authentication.Models;

namespace Rajan.Idp.Authentication.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddAzureExternalAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApp(configuration.GetSection("AzureAd"));
    }

    public static void AddAzureExternalAuth(this IServiceCollection services, AzureAdConfig config, Action<MicrosoftIdentityOptions>? configureOptions = null)
    {
        services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApp(options =>
            {
                options.Instance = config.Instance;
                options.TenantId = config.TenantId;
                options.ClientId = config.ClientId;
                options.CallbackPath = config.CallbackPath;
                options.SignedOutCallbackPath = config.SignedOutCallbackPath;
                options.TokenValidationParameters.ValidateIssuer = config.ValidateIssuer;
                
                // Allow user to override or add extra config (e.g. events)
                configureOptions?.Invoke(options);
            });
    }
}
#endif
