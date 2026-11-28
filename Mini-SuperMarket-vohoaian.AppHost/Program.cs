var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Mini_SuperMarket_vohoaian>("mini-supermarket-vohoaian");

builder.Build().Run();
