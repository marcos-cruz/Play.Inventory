using Play.Common.Repositories.Extensions;
using Play.Inventory.Api.Clients;
using Play.Inventory.Api.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddMongoDb()
                .AddMongoRepository<InventoryItem>("inventoryItens");

builder.Services.AddHttpClient<CatalogClient>(cliente =>
{
    cliente.BaseAddress = new Uri("https://localhost:5001");
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
