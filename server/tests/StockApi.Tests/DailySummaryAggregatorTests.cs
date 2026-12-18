using System.Text.Json;
using StockApi.Models;
using StockApi.Models.Yahoo;
using StockApi.Services;

namespace StockApi.Tests;

public class DailySummaryAggregatorTests
{
    private static readonly TimeZoneInfo NewYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    private static long Unix(string utc) => DateTimeOffset.Parse(utc).ToUnixTimeSeconds();

    private static YahooChartResult Chart(long[] timestamps, double?[] highs, double?[] lows, long?[] volumes) =>
        new(new YahooMeta("TEST", "America/New_York", -18000),
            timestamps,
            new YahooIndicators([new YahooQuote(highs, lows, volumes)]));

    [Fact]
    public void Averages_highs_and_lows_and_sums_volume_per_day()
    {
        var chart = Chart(
            [Unix("2026-12-01T14:30:00Z"), Unix("2026-12-01T14:45:00Z"), Unix("2026-12-02T14:30:00Z")],
            [10.0, 12.0, 20.0],
            [8.0, 9.0, 18.0],
            [100, 200, 50]);

        var days = DailySummaryAggregator.Aggregate(chart, NewYork);

        Assert.Equal(
            [
                new DailySummary(new DateOnly(2026, 12, 1), 8.5m, 11m, 300),
                new DailySummary(new DateOnly(2026, 12, 2), 18m, 20m, 50),
            ],
            days);
    }

    [Fact]
    public void Groups_by_exchange_local_date_not_utc_date()
    {
        // 00:45 UTC on Dec 2 is 19:45 on Dec 1 in New York.
        var chart = Chart(
            [Unix("2026-12-01T20:00:00Z"), Unix("2026-12-02T00:45:00Z")],
            [10.0, 20.0],
            [5.0, 15.0],
            [1, 1]);

        var day = Assert.Single(DailySummaryAggregator.Aggregate(chart, NewYork));

        Assert.Equal(new DateOnly(2026, 12, 1), day.Day);
        Assert.Equal(2, day.Volume);
    }

    [Fact]
    public void Skips_bars_with_missing_values()
    {
        var chart = Chart(
            [Unix("2026-12-01T14:30:00Z"), Unix("2026-12-01T14:45:00Z"), Unix("2026-12-01T15:00:00Z"), Unix("2026-12-01T15:15:00Z")],
            [10.0, null, 30.0, 40.0],
            [5.0, 6.0, null, 7.0],
            [100, 100, 100, null]);

        var day = Assert.Single(DailySummaryAggregator.Aggregate(chart, NewYork));

        Assert.Equal(new DailySummary(new DateOnly(2026, 12, 1), 5m, 10m, 100), day);
    }

    [Fact]
    public void Returns_days_in_date_order_and_rounds_prices_to_4_decimals()
    {
        var chart = Chart(
            [Unix("2026-12-03T14:30:00Z"), Unix("2026-12-01T14:30:00Z"), Unix("2026-12-01T14:45:00Z")],
            [1.0, 1.0, 1.00005],
            [1.0, 1.123456789, 1.123456789],
            [1, 1, 1]);

        var days = DailySummaryAggregator.Aggregate(chart, NewYork);

        Assert.Equal([new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 3)], days.Select(d => d.Day));
        Assert.Equal(1.1235m, days[0].LowAverage);
    }

    [Fact]
    public void Handles_empty_or_missing_data()
    {
        var empty = new YahooChartResult(null, null, null);

        Assert.Empty(DailySummaryAggregator.Aggregate(empty, NewYork));
    }

    [Fact]
    public void Falls_back_to_gmt_offset_when_time_zone_name_is_unknown()
    {
        var tz = DailySummaryAggregator.ResolveTimeZone(new YahooMeta("X", "Not/AZone", 19800));

        Assert.Equal(TimeSpan.FromHours(5.5), tz.BaseUtcOffset);
    }

    [Fact]
    public void Serializes_with_agreed_field_names_and_order()
    {
        var json = JsonSerializer.Serialize(
            new DailySummary(new DateOnly(2026, 12, 1), 1.5m, 2.25m, 1000),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.Equal("""{"day":"2026-12-01","lowAverage":1.5,"highAverage":2.25,"volume":1000}""", json);
    }
}
