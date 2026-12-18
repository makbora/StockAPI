/** Same rule the API enforces: letters, digits and Yahoo's punctuation (BRK-B, ^GSPC, EURUSD=X). */
export const SYMBOL_PATTERN = /^[A-Z0-9.\-^=]{1,15}$/;

export function normalizeSymbol(raw: string): string {
  return raw.trim().toUpperCase();
}

export function isValidSymbol(symbol: string): boolean {
  return SYMBOL_PATTERN.test(symbol);
}
