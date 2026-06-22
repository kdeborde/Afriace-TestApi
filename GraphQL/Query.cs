using AfriaceSampleApi.Data;
using AfriaceSampleApi.Models;

namespace AfriaceSampleApi.GraphQL;

/// <summary>GraphQL read operations over the shared <see cref="ProductStore"/>.</summary>
public class Query
{
    /// <summary>All products.</summary>
    public IEnumerable<Product> GetProducts([Service] ProductStore store) => store.All();

    /// <summary>A single product by id, or null if not found.</summary>
    public Product? GetProduct(int id, [Service] ProductStore store) => store.Get(id);
}
