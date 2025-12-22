namespace Rajan.Idp.Authentication.Models;

public class AzureAdConfig
{
    /// <summary>
    /// The Azure AD instance (e.g., https://login.microsoftonline.com/).
    /// </summary>
    public string Instance { get; set; } = "https://login.microsoftonline.com/";

    /// <summary>
    /// The Tenant ID or Domain (e.g., contoso.onmicrosoft.com).
    /// </summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>
    /// The Client ID (Application ID).
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// The Callback Path (e.g., /signin-oidc).
    /// </summary>
    public string CallbackPath { get; set; } = "/signin-oidc";

    /// <summary>
    /// The Sign-out Callback Path (e.g., /signout-callback-oidc).
    /// </summary>
    public string SignedOutCallbackPath { get; set; } = "/signout-callback-oidc";

    /// <summary>
    /// The scopes to request (e.g., "openid profile").
    /// </summary>
    public string Scopes { get; set; } = "openid profile";

    /// <summary>
    /// The type of tenant (Workforce or External).
    /// Default is Workforce.
    /// </summary>
    public TenantType TenantType { get; set; } = TenantType.Workforce;

    /// <summary>
    /// Whether to validate the issuer. Default is false.
    /// </summary>
    public bool ValidateIssuer { get; set; } = false;
}
