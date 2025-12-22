#if NET472_OR_GREATER
using Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using Microsoft.Owin.Security.Notifications;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Rajan.Idp.Authentication.Models;
using System;
using System.Threading.Tasks;

namespace Rajan.Idp.Authentication.Extensions;

public static class OwinAppBuilderExtensions
{
    public static void UseAzureExternalAuth(this IAppBuilder app, AzureAdConfig config, Action<OpenIdConnectAuthenticationOptions> configureOptions = null)
    {
        app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);

        app.UseCookieAuthentication(new CookieAuthenticationOptions());

        string authority = $"{config.Instance}{config.TenantId}";
        if (config.TenantType == TenantType.External)
        {
            // Ensure v2.0 endpoint for External (CIAM) tenants
            if (!authority.EndsWith("/v2.0"))
            {
                authority = authority.TrimEnd('/') + "/v2.0";
            }
        }

        var options = new OpenIdConnectAuthenticationOptions
        {
            ClientId = config.ClientId,
            Authority = authority,
            RedirectUri = config.CallbackPath, // Note: In OWIN this is usually the full URL, but here we might need to handle it carefully or expect full URL in config.
            PostLogoutRedirectUri = config.SignedOutCallbackPath,
            Scope = config.Scopes,
            ResponseType = "code id_token",
            TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = config.ValidateIssuer // For multi-tenant, false is common; for single tenant, true is safer
            },
            Notifications = new OpenIdConnectAuthenticationNotifications
            {
                AuthenticationFailed = OnAuthenticationFailed,
                SecurityTokenValidated = async n =>
                {
                    // Unify token retrieval: Save Access Token as a claim
                    // This matches the simplified approach for .NET Core where we might also ensure it's available.
                    if (!string.IsNullOrEmpty(n.ProtocolMessage.AccessToken))
                    {
                        var identity = n.AuthenticationTicket.Identity;
                        if (!identity.HasClaim(c => c.Type == "access_token"))
                        {
                            identity.AddClaim(new System.Security.Claims.Claim("access_token", n.ProtocolMessage.AccessToken));
                        }
                    }
                    await Task.FromResult(0);
                }
            }
        };

        // Allow user to override or add extra config (e.g. notifications)
        configureOptions?.Invoke(options);

        app.UseOpenIdConnectAuthentication(options);
    }

    private static Task OnAuthenticationFailed(AuthenticationFailedNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> context)
    {
        context.HandleResponse();
        context.Response.Write(context.Exception.Message);
        return Task.FromResult(0);
    }

    /// <summary>
    /// Configures the application to use Azure AD Bearer Authentication (for APIs).
    /// </summary>
    public static void UseAzureAdBearer(this IAppBuilder app, AzureAdConfig config)
    {
        string authority = $"{config.Instance}{config.TenantId}";
        if (config.TenantType == TenantType.External && !authority.EndsWith("/v2.0"))
        {
             authority = authority.TrimEnd('/') + "/v2.0";
        }

        app.UseWindowsAzureActiveDirectoryBearerAuthentication(
            new Microsoft.Owin.Security.ActiveDirectory.WindowsAzureActiveDirectoryBearerAuthenticationOptions
            {
                Tenant = config.TenantId, // Note: For WAAD Bearer, Tenant is mainly for discovery if Audience validation is standard.
                TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidAudience = config.ClientId,
                    ValidateIssuer = config.ValidateIssuer,
                    ValidIssuer = config.ValidateIssuer ? authority : null, // If validating, must match. 
                    // Note: We might need to ensure 'authority' is exactly what's in the token 'iss' claim.
                },
                // For manual authority setting if needed:
                // MetadataAddress = $"{authority}/.well-known/openid-configuration"
            });
    }
}
#endif
