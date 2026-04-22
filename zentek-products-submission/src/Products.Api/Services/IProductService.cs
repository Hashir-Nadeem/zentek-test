using Products.Api.Contracts;

namespace Products.Api.Services;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ProductResponse>> GetByColourAsync(string colour, CancellationToken cancellationToken = default);
}
