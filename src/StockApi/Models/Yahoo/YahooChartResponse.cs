namespace StockApi.Models.Yahoo;

// Shapes of the parts of Yahoo's v8 chart response that this API uses.
// The price/volume arrays run parallel to Timestamp and may contain nulls.

public sealed record YahooChartResponse(YahooChart? Chart);

public sealed record YahooChart(List<YahooChartResult>? Result, YahooError? Error);

public sealed record YahooError(string? Code, string? Description);

public sealed record YahooChartResult(YahooMeta? Meta, long[]? Timestamp, YahooIndicators? Indicators);

public sealed record YahooMeta(string? Symbol, string? ExchangeTimezoneName, int? Gmtoffset);

public sealed record YahooIndicators(List<YahooQuote>? Quote);

public sealed record YahooQuote(double?[]? High, double?[]? Low, long?[]? Volume);
