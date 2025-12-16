using Play.Common.Repositories.Extensions;
using Play.Inventory.Api.Clients;
using Play.Inventory.Api.Entities;

using Polly;
using Polly.Timeout;

const string CatalogResourceAddress = "https://localhost:5001";
const int OneSecond = 1;
const int RetryCount = 5;
const int HandledEventsAllowedBeforeBreaking = 3;
Random jitterer = new Random();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;
});

builder.Services.AddMongoDb()
                .AddMongoRepository<InventoryItem>("inventoryItens");

builder.Services.AddHttpClient<CatalogClient>(client =>
{
    client.BaseAddress = new Uri(CatalogResourceAddress);
})
.AddTransientHttpErrorPolicy(builder => ConfigureRetryTimeout(builder, RetryCount, jitterer))
.AddTransientHttpErrorPolicy(builder => ConfigureCircuitBreaker(builder, HandledEventsAllowedBeforeBreaking))
.AddPolicyHandler(Policy.TimeoutAsync<HttpResponseMessage>(OneSecond));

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

static Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> ConfigureRetryTimeout(PolicyBuilder<HttpResponseMessage> builder, int RetryCount, Random jitterer)
{
    return builder.Or<TimeoutRejectedException>().WaitAndRetryAsync(
        RetryCount,
        sleepDuration => TimeSpan.FromSeconds(Math.Pow(2, sleepDuration))
                      + TimeSpan.FromMilliseconds(jitterer.Next(0, 1000)),
        onRetry: (outcome, timespan, retryCount, retryAttempt) =>
        {
            //
            // Aqui poder ser adicionado log da operação que está com instabilidade ou erro.
            //
            Console.WriteLine($"{nameof(CatalogClient)} is failing... Delaying for {timespan.TotalSeconds} seconds, then making retry {retryCount}/{RetryCount}");
        }
    );
}

static Polly.CircuitBreaker.AsyncCircuitBreakerPolicy<HttpResponseMessage> ConfigureCircuitBreaker(PolicyBuilder<HttpResponseMessage> builder, int HandledEventsAllowedBeforeBreaking)
{
    return builder.Or<TimeoutRejectedException>().CircuitBreakerAsync(
        HandledEventsAllowedBeforeBreaking,
        TimeSpan.FromSeconds(15),
        onBreak: (outcome, timespan) =>
        {
            //
            // Aqui poder ser adicionado log da operação que está com instabilidade ou erro.
            //
            Console.WriteLine($"{nameof(CatalogClient)} is failing... Opening the circuit for {timespan.TotalSeconds} seconds");
        },
        onReset: () =>
        {
            //
            // Aqui poder ser adicionado log da operação que está com instabilidade ou erro.
            //
            Console.WriteLine($"{nameof(CatalogClient)} Closing the circuit");
        }
    );
}