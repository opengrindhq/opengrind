function destCity(paths) {
  const starts = new Set(paths.map((p) => p[0]));
  for (const [, b] of paths) {
    if (!starts.has(b)) return b;
  }
  return "";
}
