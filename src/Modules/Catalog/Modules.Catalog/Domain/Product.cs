using BuildingBlocks.Domain;

namespace Modules.Catalog.Domain;

public sealed class Product : AggregateRoot<ProductId>
{
    private Product()
    {
        // EF Core
    }

    private Product(ProductId id, string name, decimal price, int stockQuantity)
        : base(id)
    {
        Name = name;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public string Name { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public static Result<Product> Create(string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure<Product>(Error.Validation("Product.NameRequired", "Product name is required."));
        }

        if (price <= 0)
        {
            return Result.Failure<Product>(Error.Validation("Product.InvalidPrice", "Product price must be greater than zero."));
        }

        if (stockQuantity < 0)
        {
            return Result.Failure<Product>(Error.Validation("Product.InvalidStock", "Stock quantity cannot be negative."));
        }

        return Result.Success(new Product(ProductId.New(), name, price, stockQuantity));
    }

    public Result DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            return Result.Failure(Error.Validation("Product.InvalidQuantity", "Quantity must be greater than zero."));
        }

        if (StockQuantity < quantity)
        {
            return Result.Failure(Error.Conflict(
                "Product.InsufficientStock",
                $"Only {StockQuantity} unit(s) of '{Name}' are in stock."));
        }

        StockQuantity -= quantity;
        return Result.Success();
    }
}
