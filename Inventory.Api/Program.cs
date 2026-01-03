using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var cs = builder.Configuration.GetConnectionString("InventoryDb")
         ?? throw new InvalidOperationException("Missing ConnectionStrings:InventoryDb");

builder.Services.AddDbContext<InventoryDbContext>(opt =>
{
    opt.UseNpgsql(cs);
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<InventoryDbContext>("db");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");

app.Run();
