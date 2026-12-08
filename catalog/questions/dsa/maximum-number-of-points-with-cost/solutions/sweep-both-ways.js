function maxPoints(points) {
  const n = points[0].length;
  let best = points[0].slice();
  for (let r = 1; r < points.length; r++) {
    // fromLeft[c]: best score carried into column c from the left, paying one per column.
    const fromLeft = new Array(n);
    const fromRight = new Array(n);
    fromLeft[0] = best[0];
    for (let c = 1; c < n; c++) fromLeft[c] = Math.max(best[c], fromLeft[c - 1] - 1);
    fromRight[n - 1] = best[n - 1];
    for (let c = n - 2; c >= 0; c--) fromRight[c] = Math.max(best[c], fromRight[c + 1] - 1);
    const next = new Array(n);
    for (let c = 0; c < n; c++) next[c] = points[r][c] + Math.max(fromLeft[c], fromRight[c]);
    best = next;
  }
  return Math.max(...best);
}
