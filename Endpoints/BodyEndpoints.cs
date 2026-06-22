using System.Security.Cryptography;
using System.Xml.Serialization;
using AfriaceSampleApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AfriaceSampleApi.Endpoints;

/// <summary>Endpoints that accept a variety of request body / content types.</summary>
public static class BodyEndpoints
{
    public static IEndpointRouteBuilder MapBodyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/body").WithTags("Bodies");

        // application/json
        group.MapPost("/json", (CreateProduct input) =>
                TypedResults.Ok(new { received = "application/json", product = input }))
            .WithName("BodyJson")
            .WithSummary("Echo a JSON body.");

        // application/x-www-form-urlencoded
        group.MapPost("/form", ([FromForm] string name, [FromForm] string? category, [FromForm] decimal price) =>
                TypedResults.Ok(new { received = "application/x-www-form-urlencoded", name, category, price }))
            .WithName("BodyForm")
            .WithSummary("Echo url-encoded form fields.")
            .DisableAntiforgery();

        // multipart/form-data with a file
        group.MapPost("/upload", async (IFormFile file, [FromForm] string? note) =>
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                return TypedResults.Ok(new
                {
                    received = "multipart/form-data",
                    fileName = file.FileName,
                    contentType = file.ContentType,
                    sizeBytes = ms.Length,
                    note,
                });
            })
            .WithName("BodyUpload")
            .WithSummary("Upload a file (multipart/form-data).")
            .DisableAntiforgery();

        // text/plain (raw)
        group.MapPost("/text", async (HttpRequest req) =>
            {
                using var reader = new StreamReader(req.Body);
                var text = await reader.ReadToEndAsync();
                return TypedResults.Ok(new { received = "text/plain", length = text.Length, content = text });
            })
            .WithName("BodyText")
            .Accepts<string>("text/plain")
            .WithSummary("Echo a raw text/plain body.");

        // application/xml
        group.MapPost("/xml", async (HttpRequest req) =>
            {
                // Buffer async — XmlSerializer reads synchronously, which Kestrel disallows on the request stream.
                using var ms = new MemoryStream();
                await req.Body.CopyToAsync(ms);
                ms.Position = 0;
                try
                {
                    var serializer = new XmlSerializer(typeof(Product));
                    var product = (Product?)serializer.Deserialize(ms);
                    return Results.Ok(new { received = "application/xml", product });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { error = "Invalid XML", detail = ex.Message });
                }
            })
            .WithName("BodyXml")
            .Accepts<Product>("application/xml")
            .WithSummary("Parse an application/xml <Product> body.");

        // application/octet-stream (binary)
        group.MapPost("/binary", async (HttpRequest req) =>
            {
                using var ms = new MemoryStream();
                await req.Body.CopyToAsync(ms);
                var bytes = ms.ToArray();
                var sha = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
                return TypedResults.Ok(new { received = "application/octet-stream", sizeBytes = bytes.Length, sha256 = sha });
            })
            .WithName("BodyBinary")
            .Accepts<byte[]>("application/octet-stream")
            .WithSummary("Accept a raw binary body and return its size + sha256.");

        return app;
    }
}
