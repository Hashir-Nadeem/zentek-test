namespace Products.Api.Contracts;

public class ProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Colour { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Sku { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
