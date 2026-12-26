function minimumLines(stockPrices) {
  const points = stockPrices.slice().sort((a, b) => a[0] - b[0]);
  if (points.length <= 1) return 0;
  let lines = 1;
  for (let i = 2; i < points.length; i++) {
    const [x0, y0] = points[i - 2];
    const [x1, y1] = points[i - 1];
    const [x2, y2] = points[i];
    const riseBefore = y1 - y0, runBefore = x1 - x0;
    const riseNow = y2 - y1, runNow = x2 - x1;
    // Repeat each step until both cover the same days. They share a line only if they rise equally there.
    // The heights can pass 2^53, so work them out as BigInt.
    const heightBefore = BigInt(riseBefore) * BigInt(runNow);
    const heightNow = BigInt(riseNow) * BigInt(runBefore);
    if (heightBefore !== heightNow) lines++;
  }
  return lines;
}
