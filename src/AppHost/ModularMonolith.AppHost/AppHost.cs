using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

IResourceBuilder<PostgresDatabaseResource> database = builder
    .AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("database");

builder.AddProject<Projects.ModularMonolith_Api>("api")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
