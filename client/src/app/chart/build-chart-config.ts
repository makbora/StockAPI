import type { ChartConfiguration } from 'chart.js';
import { DailySummary } from '../models/stock-summary';

/** Colors the chart needs; read from CSS custom properties so light and dark mode each get their own. */
export interface ChartTheme {
  bar: string;
  barHover: string;
  text: string;
  textMuted: string;
  grid: string;
  tooltipBackground: string;
}

const priceFormat = new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const volumeFormat = new Intl.NumberFormat('en-US');

export function formatPrice(value: number): string {
  return priceFormat.format(value);
}

export function formatVolume(value: number): string {
  return volumeFormat.format(value);
}

/** "2026-11-19" -> "Nov 19". Parsed as a plain date so the viewer's time zone can't shift it. */
export function formatDayLabel(day: string): string {
  const [year, month, date] = day.split('-').map(Number);
  return new Date(Date.UTC(year, month - 1, date)).toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
    timeZone: 'UTC',
  });
}

/** The hover popup: a title line, then one line per value. */
export function tooltipContent(day: DailySummary): { title: string; lines: string[] } {
  return {
    title: `Day: ${day.day}`,
    lines: [
      `Volume: ${formatVolume(day.volume)}`,
      `Low average: ${formatPrice(day.lowAverage)}`,
      `High average: ${formatPrice(day.highAverage)}`,
    ],
  };
}

/** A floating bar per day, from that day's lowAverage to its highAverage. */
export function buildChartConfig(days: DailySummary[], theme: ChartTheme): ChartConfiguration<'bar'> {
  return {
    type: 'bar',
    data: {
      labels: days.map((d) => formatDayLabel(d.day)),
      datasets: [
        {
          label: 'Average low to average high',
          data: days.map((d) => [d.lowAverage, d.highAverage] as [number, number]),
          backgroundColor: theme.bar,
          hoverBackgroundColor: theme.barHover,
          borderRadius: 4,
          borderSkipped: false, // floating bars have no baseline: round both ends
          maxBarThickness: 24,
        },
      ],
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      // Hovering anywhere in a day's column shows its popup, not just the bar itself.
      interaction: { mode: 'index', intersect: false },
      plugins: {
        legend: { display: false },
        tooltip: {
          displayColors: false,
          backgroundColor: theme.tooltipBackground,
          padding: 10,
          titleMarginBottom: 6,
          callbacks: {
            title: (items) => (items.length ? tooltipContent(days[items[0].dataIndex]).title : ''),
            label: (item) => tooltipContent(days[item.dataIndex]).lines,
          },
        },
      },
      scales: {
        x: {
          grid: { display: false },
          border: { color: theme.grid },
          ticks: { color: theme.textMuted, maxRotation: 0, autoSkipPadding: 12 },
        },
        y: {
          beginAtZero: false,
          grace: '5%',
          grid: { color: theme.grid },
          border: { display: false },
          ticks: { color: theme.textMuted, callback: (value) => formatPrice(Number(value)) },
          title: { display: true, text: 'Price (average low – average high)', color: theme.text },
        },
      },
    },
  };
}
