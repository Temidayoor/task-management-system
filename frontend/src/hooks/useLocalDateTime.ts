export function utcIsoToLocalInputValue(utcIso: string): string {
  const date = new Date(utcIso);
  const offsetMs = date.getTimezoneOffset() * 60000;
  const local = new Date(date.getTime() - offsetMs);
  return local.toISOString().slice(0, 16);
}

export function localInputValueToUtcIso(localValue: string): string {
  return new Date(localValue).toISOString();
}
