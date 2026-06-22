using System.Xml.Serialization;

namespace AfriaceSampleApi.Models;

/// <summary>A sample resource used across the REST and GraphQL endpoints.</summary>
[XmlRoot("Product")]
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public bool InStock { get; set; }
    public List<string> Tags { get; set; } = new();
}

/// <summary>Payload for creating a product (no id — the server assigns it).</summary>
public record CreateProduct(string Name, string Category, decimal Price, bool InStock, List<string>? Tags);

/// <summary>Payload for a full replace (PUT).</summary>
public record UpdateProduct(string Name, string Category, decimal Price, bool InStock, List<string>? Tags);

/// <summary>Payload for a partial update (PATCH) — every field optional.</summary>
public record PatchProduct(string? Name, string? Category, decimal? Price, bool? InStock, List<string>? Tags);
