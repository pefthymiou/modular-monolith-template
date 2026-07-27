using System.Net;
using System.Net.Http.Json;

namespace ModularMonolith.Api.IntegrationTests;

public sealed class PlaceOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PlaceOrder_DecreasesProductStock()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // Arrange: create a product via the Catalog module.
        HttpResponseMessage createProductResponse = await _client.PostAsJsonAsync(
            "/catalog/products",
            new { Name = "Widget", Price = 9.99m, StockQuantity = 10 },
            cancellationToken);
        createProductResponse.EnsureSuccessStatusCode();
        ProductResponse product = (await createProductResponse.Content.ReadFromJsonAsync<ProductResponse>(cancellationToken))!;

        // Act: place an order for that product via the Ordering module. Ordering looks the product up
        // through Catalog's Contracts interface, then publishes OrderPlaced once the order is saved.
        HttpResponseMessage placeOrderResponse = await _client.PostAsJsonAsync(
            "/ordering/orders",
            new { ProductId = product.Id, Quantity = 3 },
            cancellationToken);
        placeOrderResponse.EnsureSuccessStatusCode();

        // Assert: Catalog's OrderPlaced handler decremented stock. The in-memory event bus awaits
        // handlers before PlaceOrder's response is returned, so there's no race to poll for.
        HttpResponseMessage getProductResponse = await _client.GetAsync($"/catalog/products/{product.Id}", cancellationToken);
        getProductResponse.EnsureSuccessStatusCode();
        ProductResponse updatedProduct = (await getProductResponse.Content.ReadFromJsonAsync<ProductResponse>(cancellationToken))!;

        Assert.Equal(7, updatedProduct.StockQuantity);
    }

    [Fact]
    public async Task PlaceOrder_ForUnknownProduct_ReturnsNotFound()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "/ordering/orders",
            new { ProductId = Guid.NewGuid(), Quantity = 1 },
            cancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed record ProductResponse(Guid Id, string Name, decimal Price, int StockQuantity);
}
