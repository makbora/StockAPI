import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { StockApiService } from './stock-api.service';

describe('StockApiService', () => {
  let service: StockApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(StockApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('requests the daily summary for the symbol', async () => {
    const result = firstValueFrom(service.getDailySummary('AAPL'));

    http
      .expectOne({ method: 'GET', url: '/api/stocks/AAPL/daily-summary' })
      .flush({ symbol: 'AAPL', timezone: 'America/New_York', days: [] });

    expect((await result).symbol).toBe('AAPL');
  });

  it('URL-encodes symbols such as ^GSPC', () => {
    service.getDailySummary('^GSPC').subscribe();

    http.expectOne('/api/stocks/%5EGSPC/daily-summary').flush({ symbol: '^GSPC', days: [] });
  });

  it.each([
    [404, 'No data found for "NOPE". Check the symbol and try again.'],
    [502, 'Yahoo Finance is unavailable right now. Try again in a moment.'],
    [400, `"NOPE" isn't a valid symbol.`],
    [500, 'Something went wrong (HTTP 500). Try again in a moment.'],
  ])('turns HTTP %i into a readable message', async (status, message) => {
    const result = firstValueFrom(service.getDailySummary('NOPE'));

    http.expectOne('/api/stocks/NOPE/daily-summary').flush({ title: 'x' }, { status, statusText: 'Error' });

    await expect(result).rejects.toThrow(message);
  });

  it('reports when the API cannot be reached', async () => {
    const result = firstValueFrom(service.getDailySummary('AAPL'));

    http.expectOne('/api/stocks/AAPL/daily-summary').error(new ProgressEvent('error'), { status: 0 });

    await expect(result).rejects.toThrow("Can't reach the API. Is the server running?");
  });
});
