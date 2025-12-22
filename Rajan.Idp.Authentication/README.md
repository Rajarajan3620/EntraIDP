# Rajan.Idp.Authentication

This library simplifies Azure External Tenant (Entra External ID) and Workforce Tenant integration for .NET applications. It supports both .NET 8 (via `Microsoft.Identity.Web`) and .NET Framework 4.7.2+ (via OWIN).

## Installation

Install the package via NuGet:

```bash
Install-Package Rajan.Idp.Authentication
```

## Supported Tenant Types

The library supports two tenant types:
1.  **Workforce** (Default): Standard Azure AD tenants.
2.  **External**: Microsoft Entra External ID (CIAM) tenants.

## Usage

### 1. .NET 8 (MVC / Web API)

#### Configuration (`appsettings.json`)

**For Workforce Tenant (Standard):**
```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "TenantId": "your-tenant-id",
  "ClientId": "your-client-id",
  "CallbackPath": "/signin-oidc",
  "SignedOutCallbackPath": "/signout-callback-oidc",
  "TenantType": "Workforce",
  "ValidateIssuer": false
}
```

**For External Tenant (Customer / CIAM):**
```json
"AzureAd": {
  "Instance": "https://your-tenant-subdomain.ciamlogin.com/",
  "TenantId": "your-tenant-id",
  "ClientId": "your-client-id",
  "CallbackPath": "/signin-oidc",
  "SignedOutCallbackPath": "/signout-callback-oidc",
  "TenantType": "External",
  "ValidateIssuer": false 
}
```

#### Registration (`Program.cs`)

```csharp
using Rajan.Idp.Authentication.Extensions;
using Rajan.Idp.Authentication.Models;

var builder = WebApplication.CreateBuilder(args);

// Option 1: Load from Configuration (Recommended)
// This will automatically read TenantType and ValidateIssuer from appsettings.json
builder.Services.AddAzureExternalAuth(builder.Configuration);

// Option 2: Manual Configuration
/*
builder.Services.AddAzureExternalAuth(new AzureAdConfig
{
    Instance = "https://your-tenant.ciamlogin.com/",
    TenantId = "your-tenant-id",
    ClientId = "your-client-id",
    TenantType = TenantType.External,
    ValidateIssuer = false
});
*/

var app = builder.Build();
// ...
```

### 2. .NET Framework 4.7.2 (OWIN)

#### Configuration (`Startup.cs`)

```csharp
using Rajan.Idp.Authentication.Extensions;
using Rajan.Idp.Authentication.Models;
using Owin;

public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        // Example for External Tenant
        var config = new AzureAdConfig
        {
            Instance = "https://your-tenant.ciamlogin.com/", // Critical for CIAM
            TenantId = "your-tenant-id",
            ClientId = "your-client-id",
            CallbackPath = "/signin-oidc",
            SignedOutCallbackPath = "/signout-callback-oidc",
            
            // NEW: Specify Tenant Type
            TenantType = TenantType.External,
            
            // NEW: Control Issuer Validation
            ValidateIssuer = false
        };

        app.UseAzureExternalAuth(config);
    }
}
```

## Features

### ValidateIssuer
You can now control issuer validation using the `ValidateIssuer` property.
- `false` (default): Useful for multi-tenant apps or when the issuer URL might vary.
- `true`: **Recommended for Production**. Stricter security; requires the issuer in the token to match the expected authority exactly.

### Production Configuration Example (Best Practice)

For production, you should enable strict security settings.

```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "TenantId": "your-prod-tenant-id",
  "ClientId": "your-prod-client-id",
  "CallbackPath": "/signin-oidc",
  "SignedOutCallbackPath": "/signout-callback-oidc",
  
  // Set to External if using CIAM
  "TenantType": "Workforce",
  
  // CRITICAL: Enable issuer validation in production
  "ValidateIssuer": true
}
```

### TenantType.External
When `TenantType` is set to `External`:
- The library ensures the Authority URL ends with `/v2.0` (required for OIDC discovery in CIAM).
- You should provide the CIAM-specific instance URL (e.g., `https://{domain}.ciamlogin.com/`).

### 3. API Protection (Bearer Token Validation)

#### .NET 8 (Web API)
```csharp
// In Program.cs
builder.Services.AddAzureAdBearer(builder.Configuration); 
// Or use proper overload if you have the config object
```

#### .NET Framework 4.7.2 (OWIN)
```csharp
// In Startup.Configuration
app.UseAzureAdBearer(config);
```

## Accessing User Information

Retrieve user claims easily in Controllers or Views:

```csharp
using Rajan.Idp.Authentication.Extensions;

// Get common claims
var email = User.GetEmail();
var name = User.GetName();
var oid = User.GetObjectId();
var tid = User.GetTenantId();

// NEW: Get Access Token (to call downstream APIs)
var accessToken = User.GetAccessToken();
```

