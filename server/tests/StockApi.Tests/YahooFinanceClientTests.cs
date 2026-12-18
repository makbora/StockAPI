using System.Net;
using System.Text;
using StockApi.Services;

namespace StockApi.Tests;

public class YahooFinanceClientTests
{
    private const string SampleJson = """
        {"chart":{"result":[{
          "meta":{"symbol":"AAPL","exchangeTimezoneName":"America/New_York","gmtoffset":-18000},
          "timestamp":[1764599400,1764600300],
          "indicators":{"quote":[{"high":[230.5,231.0],"low":[229.5,null],"volume":[1000,2000],"open":[1,1],"close":[1,1]}]}
        }],"error":null}}
        """;

    private const string NotFoundJson = """
        {"chart":{"result":null,"error":{"code":"Not Found","description":"No data found, symbol may be delisted"}}}
        """;

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public Uri? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            LastRequestUri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json"),
            });
        }
    }

    private static (YahooFinanceClient Client, StubHandler Handler) Create(HttpStatusCode status, string body)
    {
        var handler = new StubHandler(status, body);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://query1.finance.yahoo.com/v8/finance/chart/") };
        return (new YahooFinanceClient(http), handler);
    }

    [Fact]
    public async Task Requests_one_month_of_15_minute_bars_and_parses_the_result()
    {
        var (client, handler) = Create(HttpStatusCode.OK, SampleJson);

        var result = await client.GetLastMonthAsync("AAPL", CancellationToken.None);

        Assert.Equal(
            "https://query1.finance.yahoo.com/v8/finance/chart/AAPL?range=1mo&interval=15m&includePrePost=false",
            handler.LastRequestUri!.ToString());
        Assert.Equal("AAPL", result.Meta!.Symbol);
        Assert.Equal("America/New_York", result.Meta.ExchangeTimezoneName);
        Assert.Equal([1764599400L, 1764600300L], result.Timestamp!);
        var quote = Assert.Single(result.Indicators!.Quote!);
        Assert.Equal([229.5, null], quote.Low!);
        Assert.Equal([1000L, 2000L], quote.Volume!);
    }

    [Fact]
    public async Task Escapes_special_characters_in_the_symbol()
    {
        var (client, handler) = Create(HttpStatusCode.OK, SampleJson);

        await client.GetLastMonthAsync("^GSPC", CancellationToken.None);

        Assert.StartsWith("https://query1.finance.yahoo.com/v8/finance/chart/%5EGSPC?", handler.LastRequestUri!.AbsoluteUri);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.OK)]
    public async Task Throws_SymbolNotFound_for_unknown_symbols(HttpStatusCode status)
    {
        var (client, _) = Create(status, NotFoundJson);

        await Assert.ThrowsAsync<SymbolNotFoundException>(
            () => client.GetLastMonthAsync("NOPE", CancellationToken.None));
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "oops")]
    [InlineData(HttpStatusCode.TooManyRequests, "Too Many Requests")]
    [InlineData(HttpStatusCode.OK, """{"chart":{"result":[],"error":null}}""")]
    [InlineData(HttpStatusCode.OK, "<html>not json</html>")]
    public async Task Throws_YahooFinanceException_for_failures(HttpStatusCode status, string body)
    {
        var (client, _) = Create(status, body);

        await Assert.ThrowsAsync<YahooFinanceException>(
            () => client.GetLastMonthAsync("AAPL", CancellationToken.None));
    }
}
