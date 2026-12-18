using System.Text.Json.Serialization;

namespace StockApi.Models;

/// <summary>One trading day, aggregated from that day's 15-minute bars.</summary>
public sealed record DailySummary(
    [property: JsonPropertyOrder(0)] DateOnly Day,
    [property: JsonPropertyOrder(1)] decimal LowAverage,
    [property: JsonPropertyOrder(2)] decimal HighAverage,
    [property: JsonPropertyOrder(3)] long Volume);

public sealed record StockSummaryResponse(
    string Symbol,
    string Timezone,
    IReadOnlyList<DailySummary> Days);
