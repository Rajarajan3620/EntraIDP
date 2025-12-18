# Rajan.Idp.Authentication

This library simplifies Azure External Tenant (Entra External ID) integration for .NET applications. It supports both .NET 8 (via `Microsoft.Identity.Web`) and .NET Framework 4.7.2+ (via OWIN).

## Installation

Install the package via NuGet:

```bash
Install-Package Rajan.Idp.Authentication
```

## Usage

### .NET 8 (MVC / Web API)

1.  Add the configuration to `appsettings.json`:

    ```json
    "AzureAd": {
      "Instance": "https://login.microsoftonline.com/",
      "TenantId": "your-tenant-id",
      "ClientId": "your-client-id",
      "CallbackPath": "/signin-oidc",
      "SignedOutCallbackPath": "/signout-callback-oidc"
    }
    ```

2.  Register the service in `Program.cs`:

    ```csharp
    using Rajan.Idp.Authentication.Extensions;

    var builder = WebApplication.CreateBuilder(args);

    // Add Azure External Auth
    builder.Services.AddAzureExternalAuth(builder.Configuration);

    var app = builder.Build();
    // ...
    ```

### .NET Framework 4.7.2 (MVC / WebForms with OWIN)

1.  Ensure you have an OWIN Startup class.
2.  Configure authentication in `Startup.cs`:

    ```csharp
    using Rajan.Idp.Authentication.Extensions;
    using Rajan.Idp.Authentication.Models;
    using Owin;

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            var config = new AzureAdConfig
            {
                Instance = "https://login.microsoftonline.com/",
                TenantId = "your-tenant-id",
                ClientId = "your-client-id",
                CallbackPath = "/signin-oidc", // Ensure this matches Azure App Registration
                SignedOutCallbackPath = "/signout-callback-oidc"
            };

            app.UseAzureExternalAuth(config);
        }
    }
    ```

## Accessing User Information

You can use the provided extension methods on `ClaimsPrincipal` (e.g., `User` in Controllers) to easily retrieve user details:

```csharp
using Rajan.Idp.Authentication.Extensions;

// In a Controller or View
var email = User.GetEmail();
var name = User.GetName();
var oid = User.GetObjectId();
var tid = User.GetTenantId();

// For .NET 4.7 (WebForms/MVC) using HttpContext.Current.User
// using Rajan.Idp.Authentication.Extensions;
// var email = HttpContext.Current.User.GetEmail();
```

## Customizing Authentication (Adding Claims)

You can hook into the authentication events to add custom claims (e.g., from a database) or modify the configuration.

### .NET 8 Example

```csharp
builder.Services.AddAzureExternalAuth(builder.Configuration, options =>
{
    options.Events.OnTokenValidated = async context =>
    {
        var claimsIdentity = (ClaimsIdentity)context.Principal.Identity;
        
        // Add a custom claim
        claimsIdentity.AddClaim(new Claim("my_custom_claim", "custom_value"));
        
        await Task.CompletedTask;
    };
});
```

### .NET 4.7.2 Example

```csharp
app.UseAzureExternalAuth(config, options =>
{
    options.Notifications = new OpenIdConnectAuthenticationNotifications
    {
        SecurityTokenValidated = async context =>
        {
            var claimsIdentity = (ClaimsIdentity)context.AuthenticationTicket.Identity;
            
            // Add a custom claim
            claimsIdentity.AddClaim(new Claim("my_custom_claim", "custom_value"));
            
            await Task.CompletedTask;
        }
    };
});
```
