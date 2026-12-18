import { ChartTheme, buildChartConfig, formatDayLabel, tooltipContent } from './build-chart-config';
import { DailySummary } from '../models/stock-summary';

const theme: ChartTheme = {
  bar: '#257de0',
  barHover: '#1b64be',
  text: '#191919',
  textMuted: '#666666',
  grid: '#e8e8e8',
  tooltipBackground: '#191919',
};

const days: DailySummary[] = [
  { day: '2026-11-19', lowAverage: 348.4876, highAverage: 350.1065, volume: 30646069 },
  { day: '2026-11-20', lowAverage: 345.4428, highAverage: 347.2976, volume: 57581928 },
];

describe('buildChartConfig', () => {
  it('draws one floating bar per day from lowAverage to highAverage', () => {
    const config = buildChartConfig(days, theme);

    expect(config.type).toBe('bar');
    expect(config.data.labels).toEqual(['Nov 19', 'Nov 20']);
    expect(config.data.datasets[0].data).toEqual([
      [348.4876, 350.1065],
      [345.4428, 347.2976],
    ]);
  });

  it('does not start the price axis at zero', () => {
    const y = buildChartConfig(days, theme).options!.scales!['y'] as { beginAtZero: boolean };

    expect(y.beginAtZero).toBe(false);
  });

  it('uses the day, volume and both averages for the hover popup', () => {
    const tooltip = buildChartConfig(days, theme).options!.plugins!.tooltip!.callbacks!;
    const item = { dataIndex: 1 } as never;

    expect((tooltip.title as (items: unknown[]) => string).call(null as never, [item])).toBe('Day: 2026-11-20');
    expect((tooltip.label as (item: unknown) => string[]).call(null as never, item)).toEqual([
      'Volume: 57,581,928',
      'Low average: 345.44',
      'High average: 347.30',
    ]);
  });
});

describe('tooltipContent', () => {
  it('formats volume with separators and prices to 2 decimals', () => {
    expect(tooltipContent(days[0])).toEqual({
      title: 'Day: 2026-11-19',
      lines: ['Volume: 30,646,069', 'Low average: 348.49', 'High average: 350.11'],
    });
  });
});

describe('formatDayLabel', () => {
  it('formats the date without shifting it by time zone', () => {
    expect(formatDayLabel('2026-12-01')).toBe('Dec 1');
  });
});
