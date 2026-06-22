namespace AfriaceSampleApi.Endpoints;

/// <summary>httpbin-style helpers handy for exercising an HTTP client.</summary>
public static class HttpbinEndpoints
{
    public static IEndpointRouteBuilder MapHttpbinEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/").WithTags("Utility");

        // Reflects the whole request back as JSON — works for any method.
        group.MapMethods("/echo", new[] { "GET", "POST", "PUT", "PATCH", "DELETE", "HEAD", "OPTIONS" },
                async (HttpRequest req) =>
                {
                    string body = "";
                    if (req.ContentLength is > 0 || req.Headers.ContainsKey("Transfer-Encoding"))
                    {
                        using var reader = new StreamReader(req.Body);
                        body = await reader.ReadToEndAsync();
                    }
                    return Results.Ok(new
                    {
                        method = req.Method,
                        path = req.Path.Value,
                        query = req.Query.ToDictionary(q => q.Key, q => q.Value.ToString()),
                        headers = req.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                        contentType = req.ContentType,
                        body,
                    });
                })
            .WithName("Echo")
            .WithSummary("Reflect the request (method, headers, query, body) back as JSON.");

        // Returns the requested status code.
        group.MapGet("/status/{code:int}", (int code) =>
            {
                if (code is < 100 or > 599) return Results.BadRequest(new { error = "code must be 100-599" });
                return Results.StatusCode(code);
            })
            .WithName("Status")
            .WithSummary("Return the given HTTP status code.");

        // Echo just the request headers.
        group.MapGet("/headers", (HttpRequest req) =>
                Results.Ok(req.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())))
            .WithName("Headers")
            .WithSummary("Echo the request headers.");

        // Delay the response (test client timeouts). Capped at 10s.
        group.MapGet("/delay/{seconds:int}", async (int seconds, CancellationToken ct) =>
            {
                var clamped = Math.Clamp(seconds, 0, 10);
                await Task.Delay(TimeSpan.FromSeconds(clamped), ct);
                return Results.Ok(new { delayedSeconds = clamped });
            })
            .WithName("Delay")
            .WithSummary("Delay the response by N seconds (max 10).");

        return app;
    }
}
