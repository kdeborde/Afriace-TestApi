using System.Collections.Concurrent;
using AfriaceSampleApi.Models;

namespace AfriaceSampleApi.Data;

/// <summary>Thread-safe in-memory product store. Seeded on construction; resets on restart.</summary>
public class ProductStore
{
    private readonly ConcurrentDictionary<int, Product> _items = new();
    private int _nextId;

    public ProductStore()
    {
        var seed = new[]
        {
            new Product { Id = 1, Name = "Baobab Honey", Category = "Food", Price = 12.50m, InStock = true, Tags = { "organic", "local" } },
            new Product { Id = 2, Name = "Kente Scarf", Category = "Apparel", Price = 45.00m, InStock = true, Tags = { "handmade" } },
            new Product { Id = 3, Name = "Djembe Drum", Category = "Music", Price = 120.00m, InStock = false, Tags = { "instrument", "wood" } },
        };
        foreach (var p in seed) _items[p.Id] = p;
        _nextId = seed.Length;
    }

    public IEnumerable<Product> All() => _items.Values.OrderBy(p => p.Id);

    public Product? Get(int id) => _items.TryGetValue(id, out var p) ? p : null;

    public Product Add(CreateProduct input)
    {
        var id = Interlocked.Increment(ref _nextId);
        var product = new Product
        {
            Id = id,
            Name = input.Name,
            Category = input.Category,
            Price = input.Price,
            InStock = input.InStock,
            Tags = input.Tags ?? new(),
        };
        _items[id] = product;
        return product;
    }

    public Product? Replace(int id, UpdateProduct input)
    {
        if (!_items.ContainsKey(id)) return null;
        var product = new Product
        {
            Id = id,
            Name = input.Name,
            Category = input.Category,
            Price = input.Price,
            InStock = input.InStock,
            Tags = input.Tags ?? new(),
        };
        _items[id] = product;
        return product;
    }

    public Product? Patch(int id, PatchProduct input)
    {
        if (!_items.TryGetValue(id, out var existing)) return null;
        var product = new Product
        {
            Id = id,
            Name = input.Name ?? existing.Name,
            Category = input.Category ?? existing.Category,
            Price = input.Price ?? existing.Price,
            InStock = input.InStock ?? existing.InStock,
            Tags = input.Tags ?? existing.Tags,
        };
        _items[id] = product;
        return product;
    }

    public bool Delete(int id) => _items.TryRemove(id, out _);
}
