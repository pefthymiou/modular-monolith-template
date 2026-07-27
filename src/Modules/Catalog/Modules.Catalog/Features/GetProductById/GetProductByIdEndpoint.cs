using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Modules.Catalog.Domain;
using Modules.Catalog.Infrastructure;

namespace Modules.Catalog.Features.GetProductById;

public sealed record ProductResponse(Guid Id, string Name, decimal Price, int StockQuantity);

internal static class GetProductByIdEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/catalog/products/{id:guid}", HandleAsync)
            .WithName("GetProductById")
            .WithTags("Catalog");
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        CatalogDbContext dbContext,
        CancellationToken cancellationToken)
    {
        ProductResponse? product = await dbContext.Products
            .Where(p => p.Id == new ProductId(id))
            .Select(p => new ProductResponse(p.Id.Value, p.Name, p.Price, p.StockQuantity))
            .FirstOrDefaultAsync(cancellationToken);

        return product is not null
            ? Results.Ok(product)
            : Results.Problem(
                title: "Product.NotFound",
                detail: $"Product '{id}' was not found.",
                statusCode: StatusCodes.Status404NotFound);
    }
}
