# Modular Monolith / Vertical Slice Template

A .NET 10 / C# 14 boilerplate for a **Modular Monolith** where each module is organized internally
as **Vertical Slices**. EF Core is the default persistence, there is no MediatR and no FluentValidation.

## Why this shape (and where Clean Architecture fits)

Vertical Slice Architecture organizes code by feature (a slice owns its endpoint, request/response,
and data access) instead of by technical layer. Clean Architecture organizes by layer (Domain /
Application / Infrastructure / Presentation) with strict inward-pointing dependencies. Stacking a
full 4-layer Clean Architecture inside every slice fights the point of vertical slicing and reintroduces
the ceremony that dropping MediatR/FluentValidation was meant to avoid.

What *is* kept from Clean Architecture is its dependency-inversion rule, applied **between modules**
instead of between layers:

- A module's `Domain/` types never depend on EF Core or ASP.NET Core (enforced by
  [`ModularMonolith.ArchitectureTests`](tests/ModularMonolith.ArchitectureTests)).
- Modules never reference each other's internals - only each other's `Contracts` project (also enforced
  by architecture tests).

Inside a module, slices are just folders under `Features/` - no repository/service/controller layers.

## Solution layout

```
src/
  BuildingBlocks/
    BuildingBlocks.Domain/          Entity<TId>, AggregateRoot<TId>, ValueObject, Result/Result<T>, Error
    BuildingBlocks.Infrastructure/  IModule, IEventBus + in-memory pub/sub, Result -> IResult mapping
  Modules/
    Catalog/
      Modules.Catalog/              Domain/, Features/, Infrastructure/, CatalogModule.cs
      Modules.Catalog.Contracts/    the only surface other modules may depend on
    Ordering/
      Modules.Ordering/             same shape as Catalog
      Modules.Ordering.Contracts/
  Host/
    ModularMonolith.Api/            composition root - Program.cs registers modules, maps endpoints
  AppHost/
    ModularMonolith.AppHost/        .NET Aspire orchestration (Postgres container, dashboard)
    ModularMonolith.ServiceDefaults/
tests/
  Modules.Catalog.Tests/            domain unit tests
  Modules.Ordering.Tests/
  ModularMonolith.ArchitectureTests/  module isolation + domain purity rules
  ModularMonolith.Api.IntegrationTests/  WebApplicationFactory + Testcontainers, full HTTP flow
```

## Cross-module communication

The included `Catalog` and `Ordering` modules demonstrate both ways modules are allowed to talk to
each other:

- **Sync (query)**: `Ordering`'s `PlaceOrder` slice takes a DI-injected `ICatalogProductLookup` (from
  `Modules.Catalog.Contracts`) to check the product exists and get its price. Ordering never references
  `Modules.Catalog` itself.
- **Async (notify)**: after saving the order, `PlaceOrder` publishes `OrderPlaced` (defined in
  `Modules.Ordering.Contracts`) via `IEventBus`. Catalog's `DecrementStockOnOrderPlacedHandler`
  subscribes to it and decrements stock - Catalog depends on `Modules.Ordering.Contracts`, never the
  other way round.

`IEventBus` (`src/BuildingBlocks/BuildingBlocks.Infrastructure/Events`) is a ~30-line in-memory
pub/sub: `PublishAsync<T>` resolves `IEnumerable<IEventHandler<T>>` in a fresh DI scope and awaits them.
No MediatR, no message broker - just DI.

## Adding a new module

1. Create `src/Modules/<Name>/Modules.<Name>.Contracts` (no dependencies - just interfaces/DTOs other
   modules may use) and `src/Modules/<Name>/Modules.<Name>` (the module itself).
2. Add a `<Name>DbContext` with its own schema (`modelBuilder.HasDefaultSchema("<name>")`) and an
   `IDesignTimeDbContextFactory` so `dotnet ef migrations add` works standalone (see
   `CatalogDbContextFactory` for the pattern).
3. Implement `IModule` (`AddModule`, `MapEndpoints`, `ApplyMigrationsAsync`).
4. Register the module in `src/Host/ModularMonolith.Api/Program.cs`'s `modules` array.

## Adding a new slice to a module

Add a folder under `Features/<UseCase>/` containing the endpoint, request/response records, and a
`Validate(request) : Result` step if needed - see `Features/CreateProduct` for the pattern. Map it from
the module's `MapEndpoints`.

## Running it

**Prerequisite:** .NET 10 SDK.

### With Aspire (recommended - also needs Docker)

```bash
dotnet run --project src/AppHost/ModularMonolith.AppHost
```

This starts a Postgres container, the Api, and the Aspire dashboard (URL is printed on startup) with
OpenTelemetry wired in. Migrations are applied automatically on startup in Development.

### Without Aspire

Point `ConnectionStrings:Database` (in `appsettings.Development.json` or an environment variable) at a
Postgres instance you already have running, then:

```bash
dotnet run --project src/Host/ModularMonolith.Api
```

Open `/scalar/v1` for the OpenAPI UI.

## Testing

```bash
dotnet test
```

- `Modules.Catalog.Tests` / `Modules.Ordering.Tests`: plain domain unit tests, no infrastructure needed.
- `ModularMonolith.ArchitectureTests`: NetArchTest rules enforcing module isolation and domain purity.
- `ModularMonolith.Api.IntegrationTests`: spins up a real Postgres via Testcontainers and a real API
  host via `WebApplicationFactory`, then exercises `PlaceOrder` end-to-end to prove the cross-module
  event path actually decrements stock. **Requires Docker.**
