using Play.Common.MassTransit.Extensions;
using Play.Common.Repositories.Extensions;
using Play.Inventory.Api.Entities;

var builder = WebApplication.CreateBuilder(args);
const string AllowedOriginSetting = "AllowedOrigin";

// Add services to the container.

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddMongoDb()
                .AddMongoRepository<InventoryItem>("inventoryItens")
                .AddMongoRepository<CatalogItem>("catalogItens")
                .AddMassTransitWithRabbitMQ();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    var allowedOriginSettings = builder.Configuration.GetSection(AllowedOriginSetting)
                                                     .Get<string[]>();

    if (allowedOriginSettings != null && allowedOriginSettings.Length > 0)
    {
        app.UseCors(builder =>
        {
            builder.WithOrigins(allowedOriginSettings)
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();