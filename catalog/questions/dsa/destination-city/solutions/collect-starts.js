function destCity(paths) {
  const starts = new Set();
  for (const [start] of paths) {
    starts.add(start);
  }
  for (const [, end] of paths) {
    if (!starts.has(end)) return end; // no path leaves this city
  }
  return "";
}
