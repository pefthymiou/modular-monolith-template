using BuildingBlocks.Domain;
using Modules.Ordering.Domain;

namespace Modules.Ordering.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void Place_WithValidData_ReturnsSuccess()
    {
        Guid productId = Guid.NewGuid();

        Result<Order> result = Order.Place(productId, 3, 12.50m);

        Assert.True(result.IsSuccess);
        Assert.Equal(productId, result.Value.ProductId);
        Assert.Equal(3, result.Value.Quantity);
        Assert.Equal(37.50m, result.Value.TotalPrice);
    }

    [Theory]
    [InlineData(0, 10.0)]
    [InlineData(-1, 10.0)]
    [InlineData(1, 0.0)]
    [InlineData(1, -5.0)]
    public void Place_WithInvalidData_ReturnsFailure(int quantity, decimal unitPrice)
    {
        Result<Order> result = Order.Place(Guid.NewGuid(), quantity, unitPrice);

        Assert.True(result.IsFailure);
    }
}
