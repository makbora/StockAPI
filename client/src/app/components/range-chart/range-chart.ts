import {
  Component,
  DestroyRef,
  ElementRef,
  afterRenderEffect,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import { BarController, BarElement, CategoryScale, Chart, LinearScale, Tooltip } from 'chart.js';
import { ChartTheme, buildChartConfig, formatDayLabel, formatPrice, formatVolume } from '../../chart/build-chart-config';
import { DailySummary } from '../../models/stock-summary';

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip);

@Component({
  selector: 'app-range-chart',
  templateUrl: './range-chart.html',
  styleUrl: './range-chart.scss',
})
export class RangeChart {
  readonly symbol = input.required<string>();
  readonly days = input.required<DailySummary[]>();

  protected readonly ariaLabel = computed(
    () => `${this.symbol()}: average low to average high price for each of ${this.days().length} trading days`,
  );
  protected readonly formatDay = formatDayLabel;
  protected readonly formatPrice = formatPrice;
  protected readonly formatVolume = formatVolume;

  private readonly canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');
  private readonly darkMode = signal(false);
  private chart?: Chart<'bar'>;

  constructor() {
    const media = typeof matchMedia === 'function' ? matchMedia('(prefers-color-scheme: dark)') : undefined;
    if (media) {
      this.darkMode.set(media.matches);
      const onChange = (e: MediaQueryListEvent) => this.darkMode.set(e.matches);
      media.addEventListener('change', onChange);
      inject(DestroyRef).onDestroy(() => media.removeEventListener('change', onChange));
    }

    // Redraw whenever the data or the color scheme changes. The old chart must be
    // destroyed first or Chart.js keeps it attached to the canvas.
    afterRenderEffect(() => {
      const days = this.days();
      this.darkMode();
      const canvas = this.canvas().nativeElement;
      this.chart?.destroy();
      this.chart = new Chart(canvas, buildChartConfig(days, readTheme(canvas)));
    });

    inject(DestroyRef).onDestroy(() => this.chart?.destroy());
  }
}

function readTheme(element: HTMLElement): ChartTheme {
  const style = getComputedStyle(element);
  const get = (name: string, fallback: string) => style.getPropertyValue(name).trim() || fallback;
  return {
    bar: get('--chart-bar', '#257de0'),
    barHover: get('--chart-bar-hover', '#1b64be'),
    text: get('--text-primary', '#191919'),
    textMuted: get('--text-secondary', '#666666'),
    grid: get('--chart-grid', '#e8e8e8'),
    tooltipBackground: get('--chart-tooltip', '#191919'),
  };
}
