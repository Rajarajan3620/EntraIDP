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

                // Ensure we hook into the event to save the token as a claim for unified retrieval
                var existingOnTokenValidated = options.Events.OnTokenValidated;
                options.Events.OnTokenValidated = async context =>
                {
                    if (existingOnTokenValidated != null)
                    {
                        await existingOnTokenValidated(context);
                    }

                    // Save Access Token as a claim
                    // context.ProtocolMessage.AccessToken is available in Authorization Code flow response
                    if (!string.IsNullOrEmpty(context.ProtocolMessage?.AccessToken))
                    {
                         var identity = (System.Security.Claims.ClaimsIdentity)context.Principal.Identity;
                         if (!identity.HasClaim(c => c.Type == "access_token"))
                         {
                             identity.AddClaim(new System.Security.Claims.Claim("access_token", context.ProtocolMessage.AccessToken));
                         }
                    }
                    
                    await Task.CompletedTask;
                };
            });
    }

    /// <summary>
    /// Adds Azure AD Bearer Token authentication for APIs.
    /// </summary>
    public static void AddAzureAdBearer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(configuration.GetSection("AzureAd"));
    }

    /// <summary>
    /// Adds Azure AD Bearer Token authentication for APIs with config object.
    /// </summary>
    public static void AddAzureAdBearer(this IServiceCollection services, AzureAdConfig config)
    {
        services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(options =>
            {
                options.Audience = config.ClientId; // The token audience is usually the API's Client ID
                options.Authority = $"{config.Instance}{config.TenantId}";
                
                if (config.TenantType == TenantType.External && !options.Authority.EndsWith("/v2.0"))
                {
                     options.Authority = options.Authority.TrimEnd('/') + "/v2.0";
                }

                options.TokenValidationParameters.ValidateIssuer = config.ValidateIssuer;
            },
            options => 
            {
                options.Instance = config.Instance;
                options.TenantId = config.TenantId;
                options.ClientId = config.ClientId;
            });
    }
}
#endif
