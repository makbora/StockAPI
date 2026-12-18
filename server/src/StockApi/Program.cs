using StockApi.Endpoints;
using StockApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddMemoryCache();

builder.Services
    .AddHttpClient<IYahooFinanceClient, YahooFinanceClient>(client =>
    {
        client.BaseAddress = new Uri("https://query1.finance.yahoo.com/v8/finance/chart/");
        // Yahoo tends to reject requests (429/403) that don't look like they come from a browser.
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0 Safari/537.36");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
    })
    .AddStandardResilienceHandler();

builder.Services.AddScoped<StockSummaryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.MapStockEndpoints();

app.Run();

// Exposed so integration tests can use WebApplicationFactory<Program>.
public partial class Program;
