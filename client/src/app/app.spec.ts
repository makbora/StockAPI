import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    // jsdom has no canvas; Chart.js just skips drawing when it gets no context.
    vi.spyOn(HTMLCanvasElement.prototype, 'getContext').mockReturnValue(null);

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.restoreAllMocks());

  async function searchFor(symbol: string) {
    const fixture = TestBed.createComponent(App);
    const el = fixture.nativeElement as HTMLElement;
    await fixture.whenStable();

    const input = el.querySelector('input')!;
    input.value = symbol;
    input.dispatchEvent(new Event('input'));
    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();

    return { fixture, el };
  }

  it('shows loading, then the chart and table for the symbol', async () => {
    const { fixture, el } = await searchFor('aapl');
    expect(el.textContent).toContain('Loading');

    http.expectOne('/api/stocks/AAPL/daily-summary').flush({
      symbol: 'AAPL',
      timezone: 'America/New_York',
      days: [{ day: '2026-11-19', lowAverage: 348.4876, highAverage: 350.1065, volume: 30646069 }],
    });
    await fixture.whenStable();

    expect(el.querySelector('h2')?.textContent).toBe('AAPL');
    expect(el.querySelector('canvas')).not.toBeNull();
    expect(el.querySelector('tbody')?.textContent).toContain('30,646,069');
    expect(el.textContent).not.toContain('America/New_York');
  });

  it('shows the error message when the request fails', async () => {
    const { fixture, el } = await searchFor('NOPE');

    http.expectOne('/api/stocks/NOPE/daily-summary').flush({}, { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(el.querySelector('[role="alert"]')?.textContent).toContain('No data found for "NOPE"');
  });

  it('rejects invalid symbols without calling the API', async () => {
    const { el } = await searchFor('AA$PL');

    http.expectNone(() => true);
    expect(el.querySelector('.field-error')?.textContent).toContain('Enter 1–15 characters');
  });
});
