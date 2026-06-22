using AfriaceSampleApi.Data;
using AfriaceSampleApi.Models;

namespace AfriaceSampleApi.GraphQL;

/// <summary>GraphQL write operations over the shared <see cref="ProductStore"/>.</summary>
public class Mutation
{
    public Product AddProduct(CreateProduct input, [Service] ProductStore store) => store.Add(input);

    public Product? UpdateProduct(int id, UpdateProduct input, [Service] ProductStore store) => store.Replace(id, input);

    public bool DeleteProduct(int id, [Service] ProductStore store) => store.Delete(id);
}
