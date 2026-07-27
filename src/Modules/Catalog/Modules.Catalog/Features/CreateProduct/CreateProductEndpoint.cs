using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Modules.Catalog.Domain;
using Modules.Catalog.Infrastructure;

namespace Modules.Catalog.Features.CreateProduct;

public sealed record CreateProductRequest(string Name, decimal Price, int StockQuantity);

public sealed record CreateProductResponse(Guid Id, string Name, decimal Price, int StockQuantity);

internal static class CreateProductEndpoint
{
    public static void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/catalog/products", HandleAsync)
            .WithName("CreateProduct")
            .WithTags("Catalog");
    }

    private static async Task<IResult> HandleAsync(
        CreateProductRequest request,
        CatalogDbContext dbContext,
        CancellationToken cancellationToken)
    {
        Result<Product> productResult = Product.Create(request.Name, request.Price, request.StockQuantity);
        if (productResult.IsFailure)
        {
            return productResult.ToProblem();
        }

        Product product = productResult.Value;
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new CreateProductResponse(product.Id.Value, product.Name, product.Price, product.StockQuantity);
        return Results.Created($"/catalog/products/{response.Id}", response);
    }
}
