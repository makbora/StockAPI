import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, throwError } from 'rxjs';
import { StockSummaryResponse } from '../models/stock-summary';

@Injectable({ providedIn: 'root' })
export class StockApiService {
  private readonly http = inject(HttpClient);

  /** Errors are turned into an `Error` whose message can be shown to the user as is. */
  getDailySummary(symbol: string): Observable<StockSummaryResponse> {
    return this.http
      .get<StockSummaryResponse>(`/api/stocks/${encodeURIComponent(symbol)}/daily-summary`)
      .pipe(catchError((err: HttpErrorResponse) => throwError(() => new Error(describeError(err, symbol)))));
  }
}

export function describeError(err: HttpErrorResponse, symbol: string): string {
  switch (err.status) {
    case 400:
      return `"${symbol}" isn't a valid symbol.`;
    case 404:
      return `No data found for "${symbol}". Check the symbol and try again.`;
    case 502:
      return 'Yahoo Finance is unavailable right now. Try again in a moment.';
    case 0:
      return "Can't reach the API. Is the server running?";
    default:
      return `Something went wrong (HTTP ${err.status}). Try again in a moment.`;
  }
}
