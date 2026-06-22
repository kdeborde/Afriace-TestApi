using System.Security.Claims;
using System.Text;
using AfriaceSampleApi.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AfriaceSampleApi.Endpoints;

public record TokenRequest(string Username, string Password);

/// <summary>Token issuer plus endpoints protected by each supported auth scheme.</summary>
public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app, IConfiguration config)
    {
        var key = config["Auth:JwtKey"]!;
        var issuer = config["Auth:JwtIssuer"]!;
        var audience = config["Auth:JwtAudience"]!;
        var demoUser = config["Auth:BasicUser"]!;
        var demoPass = config["Auth:BasicPassword"]!;

        // Issue a JWT for sample credentials.
        app.MapPost("/auth/token", (TokenRequest req) =>
            {
                if (req.Username != demoUser || req.Password != demoPass)
                    return Results.Unauthorized();

                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                var descriptor = new SecurityTokenDescriptor
                {
                    Issuer = issuer,
                    Audience = audience,
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, req.Username),
                        new Claim(ClaimTypes.Name, req.Username),
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
                };
                var token = new JsonWebTokenHandler().CreateToken(descriptor);
                return Results.Ok(new { access_token = token, token_type = "Bearer", expires_in = 3600 });
            })
            .WithTags("Auth")
            .WithName("IssueToken")
            .WithSummary($"Issue a JWT. Sample creds: {demoUser} / {demoPass}.");

        var secure = app.MapGroup("/api/secure").WithTags("Auth");

        secure.MapGet("/bearer", (ClaimsPrincipal user) =>
                Results.Ok(new { scheme = "Bearer", user = user.Identity?.Name }))
            .RequireAuthorization(p => p.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser())
            .WithName("SecureBearer")
            .WithSummary("Requires a valid Bearer JWT. Get one from /auth/token.");

        secure.MapGet("/apikey", (ClaimsPrincipal user) =>
                Results.Ok(new { scheme = "ApiKey", user = user.Identity?.Name }))
            .RequireAuthorization(p => p.AddAuthenticationSchemes(ApiKeyHandler.SchemeName).RequireAuthenticatedUser())
            .WithName("SecureApiKey")
            .WithSummary("Requires a valid x-api-key header.");

        secure.MapGet("/basic", (ClaimsPrincipal user) =>
                Results.Ok(new { scheme = "Basic", user = user.Identity?.Name }))
            .RequireAuthorization(p => p.AddAuthenticationSchemes(BasicAuthHandler.SchemeName).RequireAuthenticatedUser())
            .WithName("SecureBasic")
            .WithSummary("Requires HTTP Basic credentials.");

        return app;
    }
}
