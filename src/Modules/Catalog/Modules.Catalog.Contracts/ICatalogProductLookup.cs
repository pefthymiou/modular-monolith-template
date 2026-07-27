namespace Modules.Catalog.Contracts;

/// <summary>
/// Synchronous, in-process query surface other modules use to read Catalog data.
/// This is the only type from the Catalog module other modules are allowed to depend on.
/// </summary>
public interface ICatalogProductLookup
{
    Task<ProductSummary?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default);
}

public sealed record ProductSummary(Guid Id, string Name, decimal Price);
