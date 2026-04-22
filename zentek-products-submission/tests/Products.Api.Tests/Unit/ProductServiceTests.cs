using FluentAssertions;
using Products.Api.Contracts;
using Products.Api.Data;
using Products.Api.Services;
using Xunit;

namespace Products.Api.Tests.Unit;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldTrimInputAndReturnSavedProduct()
    {
        var service = new ProductService(new InMemoryProductRepository());

        var request = new CreateProductRequest
        {
            Name = "  Running Shoes  ",
            Colour = "  Green  ",
            Price = 59.99m,
            Sku = "  SHO-GRN-500  "
        };

        var result = await service.CreateAsync(request);

        result.Id.Should().NotBeEmpty();
        result.Name.Should().Be("Running Shoes");
        result.Colour.Should().Be("Green");
        result.Price.Should().Be(59.99m);
        result.Sku.Should().Be("SHO-GRN-500");
    }

    [Fact]
    public async Task GetByColourAsync_ShouldMatchColourIgnoringCase()
    {
        var service = new ProductService(new InMemoryProductRepository());

        await service.CreateAsync(new CreateProductRequest
        {
            Name = "Desk Lamp",
            Colour = "White",
            Price = 25m
        });

        var products = await service.GetByColourAsync("white");

        products.Should().Contain(product => product.Name == "Desk Lamp" && product.Colour == "White");
    }
}
