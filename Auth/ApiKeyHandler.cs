using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AfriaceSampleApi.Auth;

/// <summary>Authenticates requests carrying a valid <c>x-api-key</c> header.</summary>
public class ApiKeyHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "ApiKey";
    public const string HeaderName = "x-api-key";

    private readonly string _expectedKey;

    public ApiKeyHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration config)
        : base(options, logger, encoder)
    {
        _expectedKey = config["Auth:ApiKey"] ?? "";
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderName, out var provided))
            return Task.FromResult(AuthenticateResult.NoResult());

        if (!string.Equals(provided, _expectedKey, StringComparison.Ordinal))
            return Task.FromResult(AuthenticateResult.Fail($"Invalid {HeaderName}."));

        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "api-key-client") }, SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
