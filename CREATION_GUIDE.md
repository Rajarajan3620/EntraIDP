# Guide: Creating the Rajan.Idp.Authentication Project

This document outlines the steps to recreate the `Rajan.Idp.Authentication` multi-targeted NuGet package.

## 1. Prerequisites
*   .NET 8 SDK
*   .NET Framework 4.7.2 Developer Pack
*   Visual Studio 2022 or VS Code

## 2. Create Solution and Project

1.  **Create Solution**:
    ```powershell
    dotnet new sln -n Rajan.Idp
    ```

2.  **Create Class Library**:
    ```powershell
    dotnet new classlib -n Rajan.Idp.Authentication
    ```

3.  **Add Project to Solution**:
    ```powershell
    dotnet sln add Rajan.Idp.Authentication/Rajan.Idp.Authentication.csproj
    ```

## 3. Configure Multi-Targeting (.csproj)

Edit `Rajan.Idp.Authentication.csproj` to support both .NET 8 and .NET 4.7.2.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <!-- Target both frameworks -->
    <TargetFrameworks>net8.0;net472</TargetFrameworks>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>latest</LangVersion>
    <GeneratePackageOnBuild>true</GeneratePackageOnBuild>
    
    <!-- NuGet Metadata -->
    <PackageId>Rajan.Idp.Authentication</PackageId>
    <Version>1.0.0</Version>
    <Authors>Rajan</Authors>
    <PackageReadmeFile>README.md</PackageReadmeFile>
  </PropertyGroup>

  <ItemGroup>
    <None Include="README.md" Pack="true" PackagePath="\" />
  </ItemGroup>

  <!-- Dependencies for .NET 8 -->
  <ItemGroup Condition="'$(TargetFramework)' == 'net8.0'">
    <PackageReference Include="Microsoft.Identity.Web" Version="3.5.0" />
    <PackageReference Include="Microsoft.Identity.Web.UI" Version="3.5.0" />
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>

  <!-- Dependencies for .NET 4.7.2 -->
  <ItemGroup Condition="'$(TargetFramework)' == 'net472'">
    <PackageReference Include="Microsoft.Owin.Security.OpenIdConnect" Version="4.2.2" />
    <PackageReference Include="Microsoft.Owin.Security.Cookies" Version="4.2.2" />
    <PackageReference Include="Microsoft.Owin.Host.SystemWeb" Version="4.2.2" />
    <Reference Include="System.Configuration" />
    <Reference Include="System.Web" />
  </ItemGroup>

</Project>
```

## 4. Implement Code

### Shared Models
Create `Models/AzureAdConfig.cs` as a standard POCO class.

### Platform-Specific Extensions
Use preprocessor directives to separate code for different frameworks.

**For .NET 8 (`Extensions/ServiceCollectionExtensions.cs`):**
```csharp
#if NET8_0_OR_GREATER
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Web;
// ...
public static void AddAzureExternalAuth(...) { ... }
#endif
```

**For .NET 4.7 (`Extensions/OwinAppBuilderExtensions.cs`):**
```csharp
#if NET472_OR_GREATER
using Owin;
using Microsoft.Owin.Security.OpenIdConnect;
// ...
public static void UseAzureExternalAuth(...) { ... }
#endif
```

### Shared Extensions
For code that works on both (like `ClaimsPrincipalExtensions.cs`), you can use standard APIs available in both, or use `#if` directives if implementation details differ.

## 5. Build and Pack

Run the following command to build and create the NuGet package:

```powershell
dotnet pack -c Release
```

The `.nupkg` file will be generated in `bin/Release`.
