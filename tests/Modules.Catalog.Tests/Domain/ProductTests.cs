using BuildingBlocks.Domain;
using Modules.Catalog.Domain;

namespace Modules.Catalog.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccess()
    {
        Result<Product> result = Product.Create("Widget", 9.99m, 10);

        Assert.True(result.IsSuccess);
        Assert.Equal("Widget", result.Value.Name);
        Assert.Equal(9.99m, result.Value.Price);
        Assert.Equal(10, result.Value.StockQuantity);
    }

    [Theory]
    [InlineData("", 9.99, 10)]
    [InlineData("Widget", 0, 10)]
    [InlineData("Widget", -1, 10)]
    [InlineData("Widget", 9.99, -1)]
    public void Create_WithInvalidData_ReturnsFailure(string name, decimal price, int stock)
    {
        Result<Product> result = Product.Create(name, price, stock);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void DecreaseStock_WithSufficientStock_Succeeds()
    {
        Product product = Product.Create("Widget", 9.99m, 10).Value;

        Result result = product.DecreaseStock(4);

        Assert.True(result.IsSuccess);
        Assert.Equal(6, product.StockQuantity);
    }

    [Fact]
    public void DecreaseStock_WithInsufficientStock_ReturnsConflict()
    {
        Product product = Product.Create("Widget", 9.99m, 3).Value;

        Result result = product.DecreaseStock(10);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public void DecreaseStock_WithZeroOrNegativeQuantity_ReturnsValidationError()
    {
        Product product = Product.Create("Widget", 9.99m, 10).Value;

        Result result = product.DecreaseStock(0);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }
}
