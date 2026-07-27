using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.Events;
using BuildingBlocks.Infrastructure.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Modules.Catalog.Contracts;
using Modules.Ordering.Contracts;
using Modules.Ordering.Domain;
using Modules.Ordering.Infrastructure;

namespace Modules.Ordering.Features.PlaceOrder;

public sealed record PlaceOrderRequest(Guid ProductId, int Quantity);

public sealed record PlaceOrderResponse(Guid Id, Guid ProductId, int Quantity, decimal TotalPrice);

internal static class PlaceOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/ordering/orders", HandleAsync)
            .WithName("PlaceOrder")
            .WithTags("Ordering");
    }

    private static async Task<IResult> HandleAsync(
        PlaceOrderRequest request,
        OrderingDbContext dbContext,
        ICatalogProductLookup catalogProductLookup,
        IEventBus eventBus,
        CancellationToken cancellationToken)
    {
        // Sync cross-module call: Ordering asks Catalog (via its Contracts interface) whether the product
        // exists and what it currently costs. Ordering never references the Catalog module directly.
        ProductSummary? product = await catalogProductLookup.GetProductAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Results.Problem(
                title: "Order.ProductNotFound",
                detail: $"Product '{request.ProductId}' was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        Result<Order> orderResult = Order.Place(product.Id, request.Quantity, product.Price);
        if (orderResult.IsFailure)
        {
            return orderResult.ToProblem();
        }

        Order order = orderResult.Value;
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        // Async cross-module notification: Catalog subscribes to this to decrement stock.
        // Ordering has no idea Catalog (or anyone else) is listening.
        await eventBus.PublishAsync(
            new OrderPlaced(order.Id.Value, order.ProductId, order.Quantity, order.PlacedAtUtc),
            cancellationToken);

        var response = new PlaceOrderResponse(order.Id.Value, order.ProductId, order.Quantity, order.TotalPrice);
        return Results.Created($"/ordering/orders/{response.Id}", response);
    }
}
