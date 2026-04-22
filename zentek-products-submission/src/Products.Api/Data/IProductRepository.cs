using Products.Api.Domain;

namespace Products.Api.Data;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Product>> GetByColourAsync(string colour, CancellationToken cancellationToken = default);
}
