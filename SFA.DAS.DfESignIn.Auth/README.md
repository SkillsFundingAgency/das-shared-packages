# SFA.DAS.DfESignIn.Auth

[SFA.DAS.DfESignIn.Auth](https://www.nuget.org/packages/SFA.DAS.DfESignIn.Auth/)

[![Build Status](https://sfa-gov-uk.visualstudio.com/Digital%20Apprenticeship%20Service/_apis/build/status%2Fdas-shared-packages-SFA.DAS.DfESignIn.Auth?repoName=SkillsFundingAgency%2Fdas-shared-packages&branchName=master)](https://sfa-gov-uk.visualstudio.com/Digital%20Apprenticeship%20Service/_build/latest?definitionId=2978&repoName=SkillsFundingAgency%2Fdas-shared-packages&branchName=master)

Library to enable provider and internal (admin) facing services to use [DfE Sign-in](https://services.signin.education.gov.uk/) for authentication.


## DfE Sign-in Auth

### Pre-requisites

* DfE Sign-in service registration (OpenID Connect client id and secret) for each client
* DfE Sign-in public API access (API service id and secret) - used to retrieve the user's roles
* Azure Table Storage, or a secure way of storing config values
* Redis (recommended for any multi-instance environment) - to store authentication tickets

## Configuration

```json
{
  "DfEOidcConfiguration": {
    "BaseUrl": "https://{DFE_SIGNIN_OIDC_URL}",          // From DfE Sign-in
    "ClientId": "{CLIENT_ID}",                           // From DfE Sign-in - used as the issuer for API tokens
    "Secret": "{CLIENT_SECRET}",                         // From DfE Sign-in
    "Scopes": "openid email profile organisation organisationid",
    "APIServiceUrl": "https://{DFE_SIGNIN_API_URL}",     // From DfE Sign-in
    "APIServiceId": "{API_SERVICE_ID}",                  // From DfE Sign-in
    "APIServiceSecret": "{API_SERVICE_SECRET}",          // From DfE Sign-in
    "LoginSlidingExpiryTimeOutInMinutes": 30,            // Defaults to 30 if not set
    "DfELoginSessionConnectionString": "RedisConnectionString"
  },
  "DfEOidcConfiguration_{ClientName}": {
    "ClientId": "{CLIENT_ID}",
    "Secret": "{CLIENT_SECRET}"
  },
  "ResourceEnvironmentName": "LOCAL",
  "NoAuthEmail": ""
}
```

The above is the minimum required configuration. For the apprenticeship service the `DfEOidcConfiguration` section is stored in shared configuration
(for example `SFA.DAS.Provider.DfeSignIn`) and, using the Azure Table storage package, can be included in the config names required for the application.

* `DfEOidcConfiguration` holds the settings shared by all clients - the OIDC `BaseUrl` (the metadata is loaded from `{BaseUrl}/.well-known/openid-configuration`),
  the space separated `Scopes` to request, and the DfE Sign-in API details used to look up the user's roles. `Scopes` is required.
* `DfEOidcConfiguration_{ClientName}` holds the OpenID Connect `ClientId` and `Secret` for the specific client, where `{ClientName}` is the name of the
  `ClientName` enum value passed in at registration, e.g. `DfEOidcConfiguration_ProviderRoatp` or `DfEOidcConfiguration_Qa`. `RoatpServiceAdmin` shares
  the `DfEOidcConfiguration_ServiceAdmin` section.
* `ResourceEnvironmentName` is used to work out the authentication cookie domain and the default signed out redirect URL (see [Client names](#client-names)).
* `NoAuthEmail` - when set to any value, stub authentication is used instead of DfE Sign-in (see [Stub Authentication](#stub-authentication)).

If `DfELoginSessionConnectionString` is not set, the library will fall back to DistributedMemoryCache for storing authentication tickets. This is suitable only
for single-instance environments (e.g. local development).

## Client names

The `ClientName` enum identifies the consuming service. It is used to select the client specific configuration section and to build the cookie domain and
default signed out redirect URL for each environment.

| ClientName | Cookie domain |
|---|---|
| `ProviderRoatp` | `.providers.apprenticeships.education.gov.uk` |
| `TraineeshipRoatp` | `.providers.traineeships.education.gov.uk` |
| `BulkStop` | `.support-tools.apprenticeships.education.gov.uk` |
| `DataLocks` | `.identify-data-locks.apprenticeships.education.gov.uk` |
| `Qa` | `.review.apprenticeships.education.gov.uk` |
| `SupportConsole` | `.console.apprenticeships.education.gov.uk` |
| `ServiceAdminAan` | `.admin-aan.apprenticeships.education.gov.uk` |
| `ServiceAdmin` / `RoatpServiceAdmin` | `apprenticeships.education.gov.uk` |

When `ResourceEnvironmentName` is `LOCAL` no cookie domain is set and the default signed out redirect is `/`.

## ICustomServiceRole

During authentication the user's active roles for the organisation they signed in with are retrieved from the DfE Sign-in API, and a claim is added to the
identity for each one. You must implement the `ICustomServiceRole` interface to control the claim type used and whether the role name or role code is
used as the claim value, an example is shown below:

```csharp
public class CustomServiceRole : ICustomServiceRole
{
    public string RoleClaimType => CustomClaimsIdentity.Service;

    public CustomServiceRoleValueType RoleValueType => CustomServiceRoleValueType.Name;
}
```

If `RoleClaimType` is null, `CustomClaimsIdentity.Service` (`http://schemas.portal.com/service`) is used.

## Claims

After successful authentication and the access code being exchanged for a token, the following claims are added to the identity, in addition to those
returned by DfE Sign-in (`sub`, `email`, `given_name`, `family_name`, `organisation` etc.):

| Claim | Value |
|---|---|
| `ClaimsIdentity.DefaultNameClaimType` | The user's display name (`given_name family_name`) |
| `CustomClaimsIdentity.DisplayName` (`http://schemas.portal.com/displayname`) | The user's display name |
| `CustomClaimsIdentity.UkPrn` (`http://schemas.portal.com/ukprn`) | The UKPRN of the user's organisation, or `0` if it has none |
| `ICustomServiceRole.RoleClaimType` | The role name or code, for each active role |
| `rolecode`, `roleId`, `roleName`, `rolenumericid` | The role details, for each active role |

Claims are only populated if the `organisation` claim is returned by DfE Sign-in, so the organisation scope must be requested. Please note that this is
executed once during the authentication process when the token is validated, if you need to update claims you'll need to log out then log in again.

The `GetClaimValue` extension method on `ClaimsPrincipal` can be used to read a claim value, returning an empty string if it is not present.

## Standard Usage

The package is designed to be used with the `SFA.DAS.Provider.Shared.UI` package.

After the configuration has been loaded, the following is required to configure DfE Sign-in. It is assumed that the `DfEOidcConfiguration` section has been
loaded and is available in `IConfiguration`. You are then able to specify the authentication cookie name, the implementation of `ICustomServiceRole`, the
client name, the signed out callback path and an override to the signed out redirect URL.

```csharp
public static class AddServiceRegistrationExtension
{
    public static void AddServiceRegistration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddAndConfigureDfESignInAuthentication(
            configuration,
            "SFA.DAS.MyService.Auth",       // Authentication cookie name
            typeof(CustomServiceRole),      // Must implement ICustomServiceRole
            ClientName.ProviderRoatp,
            "/signed-out",                  // Signed out callback path - defaults to "/signed-out"
            "");                            // Signed out redirect URL - defaults to the service URL for the ClientName and environment
    }
}
```

An authentication cookie is created which has a sliding expiry set to `LoginSlidingExpiryTimeOutInMinutes`, with the authentication ticket held in the
distributed cache. DfE Sign-in posts back to `/sign-in` after authenticating and `/signout-callback-oidc` after signing out (see `RoutePath`), these
must be registered as redirect URLs against the client in DfE Sign-in.

If authentication fails with a correlation error (for example the user has used the browser back button) the user is redirected to the signed out redirect URL.

To sign out the following should be called from the action at the signed out callback path:

```csharp
    [Route("signed-out")]
    public async Task<IActionResult> SigningOut()
    {
        var idToken = await HttpContext.GetTokenAsync("id_token");

        var authenticationProperties = new AuthenticationProperties();
        authenticationProperties.Parameters.Clear();
        authenticationProperties.Parameters.Add("id_token", idToken);

        return SignOut(
            authenticationProperties,
            CookieAuthenticationDefaults.AuthenticationScheme,
            OpenIdConnectDefaults.AuthenticationScheme);
    }
```

It is necessary to pass the id_token which will exist as part of the authentication process so that the user is correctly logged out of DfE Sign-in. After
signing out the authentication cookie is deleted and the user is redirected to the signed out redirect URL.

### Session keep alive

The package includes a `SessionKeepAliveController` which responds to `GET /service/keepalive` with `204 No Content`. This can be called from the browser
to extend the sliding expiry of the session.

## Stub Authentication

It is also possible to enable stub authentication to be used in place of DfE Sign-in for local development. This is done by setting the `NoAuthEmail`
config variable to any value. The stub signs every request in as a provider user with the following claims:

| Claim | Value |
|---|---|
| `http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name` | `10000001` |
| `http://schemas.portal.com/displayname` | `APIM Provider User` |
| `http://schemas.portal.com/service` | `DAA` |
| `http://schemas.portal.com/ukprn` | `10000001` |

When stub authentication is enabled the authentication cookie name has `.stub` appended, and signing out deletes the cookie and redirects to `/`.

An example of implementing a service using this package can be seen at:
https://github.com/SkillsFundingAgency/das-shared-packages/tree/master/SFA.DAS.DfESignIn.Auth.Samples/SFA.DAS.DfESignIn.SampleSite
