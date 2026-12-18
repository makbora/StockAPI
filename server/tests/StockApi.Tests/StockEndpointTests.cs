using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using StockApi.Models.Yahoo;
using StockApi.Services;

namespace StockApi.Tests;

public class StockEndpointTests
{
    private sealed class FakeYahoo(Func<string, YahooChartResult> handler) : IYahooFinanceClient
    {
        public int Calls { get; private set; }

        public Task<YahooChartResult> GetLastMonthAsync(string symbol, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(handler(symbol));
        }
    }

    private static HttpClient CreateClient(FakeYahoo fake) =>
        new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IYahooFinanceClient>(fake)))
            .CreateClient();

    private static YahooChartResult SampleChart(string symbol) => new(
        new YahooMeta(symbol, "America/New_York", -18000),
        [DateTimeOffset.Parse("2026-12-01T14:30:00Z").ToUnixTimeSeconds(),
         DateTimeOffset.Parse("2026-12-01T14:45:00Z").ToUnixTimeSeconds()],
        new YahooIndicators([new YahooQuote([101.0, 103.0], [99.0, 100.0], [500, 700])]));

    [Fact]
    public async Task Returns_daily_summary_json()
    {
        var fake = new FakeYahoo(SampleChart);
        var client = CreateClient(fake);

        var response = await client.GetAsync("/api/stocks/aapl/daily-summary");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Equal(
            """{"symbol":"AAPL","timezone":"America/New_York","days":[{"day":"2026-12-01","lowAverage":99.5,"highAverage":102,"volume":1200}]}""",
            json);
    }

    [Fact]
    public async Task Caches_results_per_symbol()
    {
        var fake = new FakeYahoo(SampleChart);
        var client = CreateClient(fake);

        await client.GetAsync("/api/stocks/MSFT/daily-summary");
        await client.GetAsync("/api/stocks/msft/daily-summary");

        Assert.Equal(1, fake.Calls);
    }

    [Theory]
    [InlineData("AA$PL")]
    [InlineData("WAYTOOLONGSYMBOL123")]
    public async Task Returns_400_for_invalid_symbols(string symbol)
    {
        var fake = new FakeYahoo(SampleChart);
        var client = CreateClient(fake);

        var response = await client.GetAsync($"/api/stocks/{Uri.EscapeDataString(symbol)}/daily-summary");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, fake.Calls);
    }

    [Fact]
    public async Task Returns_404_when_symbol_is_unknown()
    {
        var client = CreateClient(new FakeYahoo(s => throw new SymbolNotFoundException(s)));

        var response = await client.GetAsync("/api/stocks/NOPE/daily-summary");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Returns_502_when_yahoo_fails()
    {
        var client = CreateClient(new FakeYahoo(_ => throw new YahooFinanceException("Yahoo Finance returned HTTP 500.")));

        var response = await client.GetAsync("/api/stocks/AAPL/daily-summary");

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Upstream error", problem.RootElement.GetProperty("title").GetString());
    }
}
