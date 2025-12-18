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

        var options = new OpenIdConnectAuthenticationOptions
        {
            ClientId = config.ClientId,
            Authority = $"{config.Instance}{config.TenantId}",
            RedirectUri = config.CallbackPath, // Note: In OWIN this is usually the full URL, but here we might need to handle it carefully or expect full URL in config.
            PostLogoutRedirectUri = config.SignedOutCallbackPath,
            Scope = config.Scopes,
            ResponseType = "code id_token",
            TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuer = false // For multi-tenant, or validate against specific tenant
            },
            Notifications = new OpenIdConnectAuthenticationNotifications
            {
                AuthenticationFailed = OnAuthenticationFailed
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
}
#endif
