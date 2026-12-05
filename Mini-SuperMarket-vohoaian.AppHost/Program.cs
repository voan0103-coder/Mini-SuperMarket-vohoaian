var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.MiniSupermarket_API>("minisupermarket-api");

builder.Build().Run();
