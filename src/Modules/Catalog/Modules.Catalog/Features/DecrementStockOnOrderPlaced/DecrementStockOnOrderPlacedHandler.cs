using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.Events;
using Microsoft.EntityFrameworkCore;
using Modules.Catalog.Domain;
using Modules.Catalog.Infrastructure;
using Modules.Ordering.Contracts;

namespace Modules.Catalog.Features.DecrementStockOnOrderPlaced;

/// <summary>
/// Reacts to Ordering's <see cref="OrderPlaced"/> integration event. Catalog depends on
/// Modules.Ordering.Contracts (not the other way around) to keep the coupling direction explicit.
/// </summary>
internal sealed class DecrementStockOnOrderPlacedHandler(CatalogDbContext dbContext) : IEventHandler<OrderPlaced>
{
    public async Task HandleAsync(OrderPlaced integrationEvent, CancellationToken cancellationToken = default)
    {
        Product? product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == new ProductId(integrationEvent.ProductId), cancellationToken);

        if (product is null)
        {
            return;
        }

        Result result = product.DecreaseStock(integrationEvent.Quantity);
        if (result.IsFailure)
        {
            // Template boilerplate: a real system would log this and/or route it through an
            // outbox/dead-letter mechanism instead of silently dropping the event.
            return;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
