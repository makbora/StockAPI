using System.Text.RegularExpressions;
using StockApi.Models;
using StockApi.Services;

namespace StockApi.Endpoints;

public static partial class StockEndpoints
{
    // Letters, digits and the punctuation Yahoo uses: BRK-B, BRK.B, ^GSPC, EURUSD=X.
    [GeneratedRegex(@"^[A-Z0-9.\-^=]{1,15}$")]
    private static partial Regex SymbolPattern();

    public static IEndpointRouteBuilder MapStockEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/stocks/{symbol}/daily-summary", GetDailySummary)
            .WithName("GetDailySummary")
            .WithSummary("Daily low/high averages and total volume for the last month, from 15-minute bars.")
            .Produces<StockSummaryResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status502BadGateway);

        return app;
    }

    private static async Task<IResult> GetDailySummary(
        string symbol,
        StockSummaryService service,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var normalized = symbol.Trim().ToUpperInvariant();
        if (!SymbolPattern().IsMatch(normalized))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid symbol",
                detail: "Use 1-15 characters: letters, digits, '.', '-', '^' or '='.");
        }

        try
        {
            return Results.Ok(await service.GetDailySummaryAsync(normalized, cancellationToken));
        }
        catch (SymbolNotFoundException ex)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Symbol not found",
                detail: ex.Message);
        }
        catch (YahooFinanceException ex)
        {
            loggerFactory.CreateLogger(typeof(StockEndpoints))
                .LogWarning(ex, "Yahoo Finance request failed for {Symbol}", normalized);

            return Results.Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Upstream error",
                detail: ex.Message);
        }
    }
}
