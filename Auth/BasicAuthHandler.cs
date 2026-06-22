using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AfriaceSampleApi.Auth;

/// <summary>Authenticates HTTP Basic credentials (<c>Authorization: Basic base64(user:pass)</c>).</summary>
public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Basic";

    private readonly string _user;
    private readonly string _pass;

    public BasicAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration config)
        : base(options, logger, encoder)
    {
        _user = config["Auth:BasicUser"] ?? "";
        _pass = config["Auth:BasicPassword"] ?? "";
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var header))
            return Task.FromResult(AuthenticateResult.NoResult());

        var value = header.ToString();
        if (!value.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        string user, pass;
        try
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(value["Basic ".Length..].Trim()));
            var sep = decoded.IndexOf(':');
            if (sep < 0) return Task.FromResult(AuthenticateResult.Fail("Malformed Basic credentials."));
            user = decoded[..sep];
            pass = decoded[(sep + 1)..];
        }
        catch (FormatException)
        {
            return Task.FromResult(AuthenticateResult.Fail("Malformed Basic credentials."));
        }

        if (user != _user || pass != _pass)
            return Task.FromResult(AuthenticateResult.Fail("Invalid username or password."));

        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user) }, SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers.WWWAuthenticate = "Basic realm=\"afriace-sample-api\"";
        return base.HandleChallengeAsync(properties);
    }
}
