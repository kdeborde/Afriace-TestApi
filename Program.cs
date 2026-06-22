using System.Text;
using AfriaceSampleApi.Auth;
using AfriaceSampleApi.Data;
using AfriaceSampleApi.Endpoints;
using AfriaceSampleApi.GraphQL;
using AfriaceSampleApi.OpenApi;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Shared in-memory data store (REST + GraphQL).
builder.Services.AddSingleton<ProductStore>();

// --- OpenAPI (built-in) + security scheme documentation ---
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<SecuritySchemeTransformer>();
});

// --- Authentication: three schemes side by side ---
var jwtKey = builder.Configuration["Auth:JwtKey"]!;
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Auth:JwtIssuer"],
            ValidAudience = builder.Configuration["Auth:JwtAudience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        };
    })
    .AddScheme<AuthenticationSchemeOptions, ApiKeyHandler>(ApiKeyHandler.SchemeName, _ => { })
    .AddScheme<AuthenticationSchemeOptions, BasicAuthHandler>(BasicAuthHandler.SchemeName, _ => { });
builder.Services.AddAuthorization();

// --- CORS: permissive so a browser-based client can call freely ---
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// --- GraphQL (HotChocolate) ---
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// OpenAPI doc + Scalar reference UI.
app.MapOpenApi();                       // /openapi/v1.json
app.MapScalarApiReference();            // /scalar
app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

// REST endpoints.
app.MapProductEndpoints();
app.MapBodyEndpoints();
app.MapHttpbinEndpoints();
app.MapAuthEndpoints(app.Configuration);

// GraphQL endpoint + Nitro IDE.
app.MapGraphQL("/graphql");

app.Run();
