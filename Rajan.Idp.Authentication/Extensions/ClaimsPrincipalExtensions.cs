using System.Linq;
using System.Security.Claims;
using System.Security.Principal;

namespace Rajan.Idp.Authentication.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Gets the user's email address from claims.
    /// Checks ClaimTypes.Email, "preferred_username", and "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress".
    /// </summary>
    public static string? GetEmail(this ClaimsPrincipal principal)
    {
        return principal?.FindFirst(ClaimTypes.Email)?.Value
            ?? principal?.FindFirst("preferred_username")?.Value
            ?? principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;
    }

    /// <summary>
    /// Gets the user's name from claims.
    /// Checks ClaimTypes.Name and "name".
    /// </summary>
    public static string? GetName(this ClaimsPrincipal principal)
    {
        return principal?.FindFirst(ClaimTypes.Name)?.Value
            ?? principal?.FindFirst("name")?.Value;
    }

    /// <summary>
    /// Gets the user's Object ID (oid) from claims.
    /// </summary>
    public static string? GetObjectId(this ClaimsPrincipal principal)
    {
        return principal?.FindFirst("oid")?.Value
            ?? principal?.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
    }

    /// <summary>
    /// Gets the user's Tenant ID (tid) from claims.
    /// </summary>
    public static string? GetTenantId(this ClaimsPrincipal principal)
    {
        return principal?.FindFirst("tid")?.Value
            ?? principal?.FindFirst("http://schemas.microsoft.com/identity/claims/tenantid")?.Value;
    }

    /// <summary>
    /// Gets the Access Token from claims (if saved during authentication).
    /// </summary>
    public static string? GetAccessToken(this ClaimsPrincipal principal)
    {
        return principal?.FindFirst("access_token")?.Value;
    }


    #region IPrincipal Extensions (for .NET 4.7 HttpContext.Current.User)

    public static string? GetEmail(this IPrincipal principal) => (principal as ClaimsPrincipal)?.GetEmail();

    public static string? GetName(this IPrincipal principal) => (principal as ClaimsPrincipal)?.GetName();

    public static string? GetObjectId(this IPrincipal principal) => (principal as ClaimsPrincipal)?.GetObjectId();

    public static string? GetTenantId(this IPrincipal principal) => (principal as ClaimsPrincipal)?.GetTenantId();

    #endregion
}
