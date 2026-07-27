using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Ordering.Domain;
using Modules.Ordering.Infrastructure;

namespace Modules.Ordering.Features.GetOrderById;

public sealed record OrderResponse(Guid Id, Guid ProductId, int Quantity, decimal TotalPrice, DateTime PlacedAtUtc);

internal static class GetOrderByIdEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/ordering/orders/{id:guid}", HandleAsync)
            .WithName("GetOrderById")
            .WithTags("Ordering");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        OrderingDbContext dbContext,
        CancellationToken cancellationToken)
    {
        OrderResponse? order = await dbContext.Orders
            .Where(o => o.Id == new OrderId(id))
            .Select(o => new OrderResponse(o.Id.Value, o.ProductId, o.Quantity, o.TotalPrice, o.PlacedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return order is not null
            ? Results.Ok(order)
            : Results.Problem(
                title: "Order.NotFound",
                detail: $"Order '{id}' was not found.",
                statusCode: StatusCodes.Status404NotFound);
    }
}
