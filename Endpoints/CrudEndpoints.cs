using AfriaceSampleApi.Data;
using AfriaceSampleApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AfriaceSampleApi.Endpoints;

/// <summary>CRUD over /api/products exercising every HTTP verb.</summary>
public static class CrudEndpoints
{
    private const string AllowedMethods = "GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS";

    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", (ProductStore store) => TypedResults.Ok(store.All()))
            .WithName("ListProducts")
            .WithSummary("List all products.");

        group.MapGet("/{id:int}", Results<Ok<Product>, NotFound> (int id, ProductStore store) =>
                store.Get(id) is { } p ? TypedResults.Ok(p) : TypedResults.NotFound())
            .WithName("GetProduct")
            .WithSummary("Get a single product by id.");

        group.MapPost("/", (CreateProduct input, ProductStore store) =>
            {
                var created = store.Add(input);
                return TypedResults.Created($"/api/products/{created.Id}", created);
            })
            .WithName("CreateProduct")
            .WithSummary("Create a product from a JSON body.");

        group.MapPut("/{id:int}", Results<Ok<Product>, NotFound> (int id, UpdateProduct input, ProductStore store) =>
                store.Replace(id, input) is { } p ? TypedResults.Ok(p) : TypedResults.NotFound())
            .WithName("ReplaceProduct")
            .WithSummary("Fully replace a product (PUT).");

        group.MapMethods("/{id:int}", new[] { "PATCH" },
                Results<Ok<Product>, NotFound> (int id, PatchProduct input, ProductStore store) =>
                    store.Patch(id, input) is { } p ? TypedResults.Ok(p) : TypedResults.NotFound())
            .WithName("PatchProduct")
            .WithSummary("Partially update a product (PATCH). Omitted fields are unchanged.");

        group.MapDelete("/{id:int}", Results<NoContent, NotFound> (int id, ProductStore store) =>
                store.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound())
            .WithName("DeleteProduct")
            .WithSummary("Delete a product.");

        // HEAD — headers only, no body. 200 if it exists, 404 otherwise.
        group.MapMethods("/{id:int}", new[] { "HEAD" }, (int id, ProductStore store, HttpResponse res) =>
            {
                if (store.Get(id) is null) return Results.NotFound();
                res.Headers.Append("X-Resource-Exists", "true");
                return Results.Ok();
            })
            .WithName("HeadProduct")
            .WithSummary("Check existence of a product (HEAD, no body).");

        // OPTIONS — advertise the supported methods via the Allow header.
        group.MapMethods("/", new[] { "OPTIONS" }, (HttpResponse res) =>
            {
                res.Headers.Append("Allow", AllowedMethods);
                return Results.NoContent();
            })
            .WithName("OptionsProducts")
            .WithSummary("List supported methods (OPTIONS) via the Allow header.");

        return app;
    }
}
