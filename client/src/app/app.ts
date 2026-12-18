import { Component, DestroyRef, inject, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { RangeChart } from './components/range-chart/range-chart';
import { SymbolSearch } from './components/symbol-search/symbol-search';
import { StockSummaryResponse } from './models/stock-summary';
import { StockApiService } from './services/stock-api.service';

@Component({
  selector: 'app-root',
  imports: [SymbolSearch, RangeChart],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly api = inject(StockApiService);
  private request?: Subscription;

  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly result = signal<StockSummaryResponse | null>(null);

  constructor() {
    inject(DestroyRef).onDestroy(() => this.request?.unsubscribe());
  }

  protected search(symbol: string): void {
    // A new search replaces any request still in flight.
    this.request?.unsubscribe();
    this.loading.set(true);
    this.error.set(null);
    this.result.set(null);

    this.request = this.api.getDailySummary(symbol).subscribe({
      next: (response) => {
        this.result.set(response);
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.error.set(err.message);
        this.loading.set(false);
      },
    });
  }
}
