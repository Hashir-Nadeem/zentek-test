using System.Collections.Concurrent;
using Products.Api.Domain;

namespace Products.Api.Data;

public class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public InMemoryProductRepository()
    {
        AddSeed("Cotton Shirt", "Blue", 29.99m, "CLO-BLU-001");
        AddSeed("Travel Mug", "Black", 14.50m, "HOM-BLK-102");
        AddSeed("Notebook", "Red", 7.25m, "OFF-RED-305");
    }

    public Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        product.Id = product.Id == Guid.Empty ? Guid.NewGuid() : product.Id;
        product.CreatedAtUtc = product.CreatedAtUtc == default ? DateTimeOffset.UtcNow : product.CreatedAtUtc;

        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var products = _products.Values
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Colour)
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<Product>>(products);
    }

    public Task<IReadOnlyCollection<Product>> GetByColourAsync(string colour, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var cleanColour = colour.Trim();

        var products = _products.Values
            .Where(product => string.Equals(product.Colour, cleanColour, StringComparison.OrdinalIgnoreCase))
            .OrderBy(product => product.Name)
            .ToArray();

        return Task.FromResult<IReadOnlyCollection<Product>>(products);
    }

    private void AddSeed(string name, string colour, decimal price, string sku)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Colour = colour,
            Price = price,
            Sku = sku,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _products[product.Id] = product;
    }
}
