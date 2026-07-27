using BuildingBlocks.Infrastructure.Events;
using BuildingBlocks.Infrastructure.Modules;
using Modules.Catalog;
using Modules.Ordering;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

IModule[] modules = [new CatalogModule(), new OrderingModule()];

builder.Services.AddInMemoryEventBus();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

foreach (IModule module in modules)
{
    module.AddModule(builder.Services, builder.Configuration);
}

WebApplication app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    foreach (IModule module in modules)
    {
        await module.ApplyMigrationsAsync(app.Services);
    }
}

foreach (IModule module in modules)
{
    module.MapEndpoints(app);
}

app.Run();
