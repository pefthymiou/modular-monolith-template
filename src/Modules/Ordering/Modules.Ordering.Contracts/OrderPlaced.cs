namespace Modules.Ordering.Contracts;

/// <summary>
/// Integration event published by the Ordering module after an order is successfully placed.
/// Other modules (e.g. Catalog) subscribe to this to react without Ordering knowing who's listening.
/// </summary>
public sealed record OrderPlaced(Guid OrderId, Guid ProductId, int Quantity, DateTime OccurredOnUtc);
