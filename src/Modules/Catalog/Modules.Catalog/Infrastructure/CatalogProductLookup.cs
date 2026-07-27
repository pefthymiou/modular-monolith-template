using Microsoft.EntityFrameworkCore;
using Modules.Catalog.Contracts;
using Modules.Catalog.Domain;

namespace Modules.Catalog.Infrastructure;

internal sealed class CatalogProductLookup(CatalogDbContext dbContext) : ICatalogProductLookup
{
    public Task<ProductSummary?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default) =>
        dbContext.Products
            .Where(p => p.Id == new ProductId(productId))
            .Select(p => new ProductSummary(p.Id.Value, p.Name, p.Price))
            .FirstOrDefaultAsync(cancellationToken);
}
