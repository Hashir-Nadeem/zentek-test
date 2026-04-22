using System.ComponentModel.DataAnnotations;

namespace Products.Api.Contracts;

public class CreateProductRequest
{
    [Required]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40, MinimumLength = 2)]
    public string Colour { get; set; } = string.Empty;

    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    [StringLength(50)]
    public string? Sku { get; set; }
}
