using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Products.Api.Contracts;
using Xunit;

namespace Products.Api.Tests.Integration;

public class ProductsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ApiKey = "local-dev-api-key";
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_ShouldBeAnonymous()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Products_ShouldReturnUnauthorized_WhenApiKeyIsMissing()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateAndFilterProducts_ShouldWorkWithApiKey()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", ApiKey);

        var createResponse = await client.PostAsJsonAsync("/api/products", new CreateProductRequest
        {
            Name = "Rain Jacket",
            Colour = "Yellow",
            Price = 89.95m,
            Sku = "OUT-YEL-808"
        });

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var product = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();
        product.Should().NotBeNull();
        product!.Colour.Should().Be("Yellow");

        var filteredProducts = await client.GetFromJsonAsync<ProductResponse[]>("/api/products/colour/yellow");

        filteredProducts.Should().NotBeNull();
        filteredProducts!.Should().Contain(x => x.Id == product.Id);
    }
}
