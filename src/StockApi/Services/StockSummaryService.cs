using Microsoft.Extensions.Caching.Memory;
using StockApi.Models;

namespace StockApi.Services;

/// <summary>Fetches a symbol's bars from Yahoo, aggregates them per day, and caches the result.</summary>
public sealed class StockSummaryService(IYahooFinanceClient yahoo, IMemoryCache cache)
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    /// <param name="symbol">An already validated, upper-case symbol.</param>
    public async Task<StockSummaryResponse> GetDailySummaryAsync(string symbol, CancellationToken cancellationToken)
    {
        var cacheKey = $"daily-summary:{symbol}";
        if (cache.TryGetValue(cacheKey, out StockSummaryResponse? cached) && cached is not null)
        {
            return cached;
        }

        var chart = await yahoo.GetLastMonthAsync(symbol, cancellationToken);
        var timeZone = DailySummaryAggregator.ResolveTimeZone(chart.Meta);

        var response = new StockSummaryResponse(
            Symbol: chart.Meta?.Symbol ?? symbol,
            Timezone: chart.Meta?.ExchangeTimezoneName ?? timeZone.Id,
            Days: DailySummaryAggregator.Aggregate(chart, timeZone));

        cache.Set(cacheKey, response, CacheDuration);
        return response;
    }
}
