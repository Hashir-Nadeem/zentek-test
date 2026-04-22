using Products.Api.Contracts;
using Products.Api.Data;
using Products.Api.Domain;

namespace Products.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Colour = request.Colour.Trim(),
            Price = request.Price,
            Sku = string.IsNullOrWhiteSpace(request.Sku) ? null : request.Sku.Trim(),
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        var savedProduct = await _repository.CreateAsync(product, cancellationToken);
        return Map(savedProduct);
    }

    public async Task<IReadOnlyCollection<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        return products.Select(Map).ToArray();
    }

    public async Task<IReadOnlyCollection<ProductResponse>> GetByColourAsync(string colour, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(colour))
        {
            return Array.Empty<ProductResponse>();
        }

        var products = await _repository.GetByColourAsync(colour, cancellationToken);
        return products.Select(Map).ToArray();
    }

    private static ProductResponse Map(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Colour = product.Colour,
            Price = product.Price,
            Sku = product.Sku,
            CreatedAtUtc = product.CreatedAtUtc
        };
    }
}
