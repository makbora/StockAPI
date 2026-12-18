using StockApi.Models;
using StockApi.Models.Yahoo;

namespace StockApi.Services;

/// <summary>Turns Yahoo's 15-minute bars into one summary per trading day.</summary>
public static class DailySummaryAggregator
{
    private const int PriceDecimals = 4;

    /// <summary>
    /// Groups bars by their date in the exchange's own time zone. Bars missing a high, low
    /// or volume are skipped. Low/high averages are the means of the bars' lows and highs;
    /// volume is the sum of the bars' volumes.
    /// </summary>
    public static IReadOnlyList<DailySummary> Aggregate(YahooChartResult chart, TimeZoneInfo exchangeTimeZone)
    {
        var timestamps = chart.Timestamp ?? [];
        var quote = chart.Indicators?.Quote?.FirstOrDefault();
        var highs = quote?.High ?? [];
        var lows = quote?.Low ?? [];
        var volumes = quote?.Volume ?? [];

        var count = new[] { timestamps.Length, highs.Length, lows.Length, volumes.Length }.Min();

        var bars = new List<(DateOnly Day, double High, double Low, long Volume)>(count);
        for (var i = 0; i < count; i++)
        {
            if (highs[i] is not { } high || lows[i] is not { } low || volumes[i] is not { } volume)
            {
                continue;
            }

            var utc = DateTimeOffset.FromUnixTimeSeconds(timestamps[i]);
            var local = TimeZoneInfo.ConvertTime(utc, exchangeTimeZone);
            bars.Add((DateOnly.FromDateTime(local.DateTime), high, low, volume));
        }

        return bars
            .GroupBy(b => b.Day)
            .OrderBy(g => g.Key)
            .Select(g => new DailySummary(
                Day: g.Key,
                LowAverage: RoundPrice(g.Average(b => b.Low)),
                HighAverage: RoundPrice(g.Average(b => b.High)),
                Volume: g.Sum(b => b.Volume)))
            .ToList();
    }

    /// <summary>
    /// Uses Yahoo's IANA time zone name (e.g. America/New_York); falls back to its fixed
    /// GMT offset, then to UTC.
    /// </summary>
    public static TimeZoneInfo ResolveTimeZone(YahooMeta? meta)
    {
        if (!string.IsNullOrWhiteSpace(meta?.ExchangeTimezoneName))
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(meta.ExchangeTimezoneName);
            }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
            {
                // Fall through to the offset.
            }
        }

        if (meta?.Gmtoffset is { } offsetSeconds)
        {
            var offset = TimeSpan.FromSeconds(offsetSeconds);
            var name = $"UTC{(offset < TimeSpan.Zero ? "-" : "+")}{offset:hh\\:mm}";
            return TimeZoneInfo.CreateCustomTimeZone(name, offset, name, name);
        }

        return TimeZoneInfo.Utc;
    }

    private static decimal RoundPrice(double value) =>
        Math.Round((decimal)value, PriceDecimals, MidpointRounding.AwayFromZero);
}
