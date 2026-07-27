using BuildingBlocks.Domain;

namespace Modules.Ordering.Domain;

public sealed class Order : AggregateRoot<OrderId>
{
    private Order()
    {
        // EF Core
    }

    private Order(OrderId id, Guid productId, int quantity, decimal unitPrice)
        : base(id)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
        PlacedAtUtc = DateTime.UtcNow;
    }

    public Guid ProductId { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    public DateTime PlacedAtUtc { get; private set; }

    public static Result<Order> Place(Guid productId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            return Result.Failure<Order>(Error.Validation("Order.InvalidQuantity", "Quantity must be greater than zero."));
        }

        if (unitPrice <= 0)
        {
            return Result.Failure<Order>(Error.Validation("Order.InvalidPrice", "Unit price must be greater than zero."));
        }

        return Result.Success(new Order(OrderId.New(), productId, quantity, unitPrice));
    }
}
