import { Component, input, output, signal } from '@angular/core';
import { isValidSymbol, normalizeSymbol } from '../../models/symbol';

@Component({
  selector: 'app-symbol-search',
  templateUrl: './symbol-search.html',
  styleUrl: './symbol-search.scss',
})
export class SymbolSearch {
  readonly busy = input(false);
  readonly search = output<string>();

  protected readonly value = signal('');
  protected readonly error = signal<string | null>(null);

  protected onInput(event: Event): void {
    this.value.set((event.target as HTMLInputElement).value);
    this.error.set(null);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const symbol = normalizeSymbol(this.value());
    if (!isValidSymbol(symbol)) {
      this.error.set('Enter 1–15 characters: letters, digits, ".", "-", "^" or "=".');
      return;
    }
    this.value.set(symbol);
    this.search.emit(symbol);
  }
}
