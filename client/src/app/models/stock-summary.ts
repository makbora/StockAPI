/** One trading day, as returned by the API. */
export interface DailySummary {
  /** ISO date, e.g. "2026-11-19". */
  day: string;
  lowAverage: number;
  highAverage: number;
  volume: number;
}

/** Response of GET /api/stocks/{symbol}/daily-summary. The API also sends `timezone`, which the client doesn't use. */
export interface StockSummaryResponse {
  symbol: string;
  days: DailySummary[];
}
