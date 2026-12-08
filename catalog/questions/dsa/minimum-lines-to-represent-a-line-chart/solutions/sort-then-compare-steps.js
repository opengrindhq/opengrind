function minimumLines(stockPrices) {
  const points = stockPrices.slice().sort((a, b) => a[0] - b[0]);
  if (points.length <= 1) return 0;
  let lines = 1;
  for (let i = 2; i < points.length; i++) {
    const [x0, y0] = points[i - 2];
    const [x1, y1] = points[i - 1];
    const [x2, y2] = points[i];
    // Products can pass 2^53, so compare them as BigInt.
    const left = BigInt(y1 - y0) * BigInt(x2 - x1);
    const right = BigInt(y2 - y1) * BigInt(x1 - x0);
    if (left !== right) lines++;
  }
  return lines;
}
