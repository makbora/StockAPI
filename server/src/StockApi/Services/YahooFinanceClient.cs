using System.Net;
using System.Text.Json;
using Polly.Timeout;
using StockApi.Models.Yahoo;

namespace StockApi.Services;

public interface IYahooFinanceClient
{
    /// <summary>Fetches the last month of 15-minute bars for a symbol.</summary>
    /// <exception cref="SymbolNotFoundException">Yahoo has no data for the symbol.</exception>
    /// <exception cref="YahooFinanceException">Yahoo failed or returned something unusable.</exception>
    Task<YahooChartResult> GetLastMonthAsync(string symbol, CancellationToken cancellationToken);
}

public sealed class YahooFinanceClient(HttpClient http) : IYahooFinanceClient
{
    public async Task<YahooChartResult> GetLastMonthAsync(string symbol, CancellationToken cancellationToken)
    {
        var url = $"{Uri.EscapeDataString(symbol)}?range=1mo&interval=15m&includePrePost=false";

        HttpResponseMessage response;
        try
        {
            response = await http.GetAsync(url, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TimeoutRejectedException
                                   || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new YahooFinanceException("Could not reach Yahoo Finance.", ex);
        }

        using (response)
        {
            YahooChartResponse? body = null;
            try
            {
                body = await response.Content.ReadFromJsonAsync<YahooChartResponse>(cancellationToken);
            }
            catch (JsonException)
            {
                // Handled below: a non-JSON body is either an HTTP error or an unusable response.
            }

            var error = body?.Chart?.Error;
            if (response.StatusCode == HttpStatusCode.NotFound
                || string.Equals(error?.Code, "Not Found", StringComparison.OrdinalIgnoreCase))
            {
                throw new SymbolNotFoundException(symbol);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new YahooFinanceException(
                    $"Yahoo Finance returned HTTP {(int)response.StatusCode}.");
            }

            if (error is not null)
            {
                throw new YahooFinanceException(
                    $"Yahoo Finance returned an error: {error.Description ?? error.Code}");
            }

            return body?.Chart?.Result?.FirstOrDefault()
                ?? throw new YahooFinanceException("Yahoo Finance returned no chart data.");
        }
    }
}

public sealed class SymbolNotFoundException(string symbol)
    : Exception($"No data found for symbol '{symbol}'.")
{
    public string Symbol { get; } = symbol;
}

public sealed class YahooFinanceException(string message, Exception? inner = null)
    : Exception(message, inner);
