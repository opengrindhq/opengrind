function getMaximumGenerated(n) {
  if (n === 0) return 0;
  const values = new Array(n + 1).fill(0);
  values[1] = 1;
  let best = 1;
  for (let k = 2; k <= n; k++) {
    values[k] = k % 2 === 0 ? values[k / 2] : values[(k - 1) / 2] + values[(k + 1) / 2];
    best = Math.max(best, values[k]);
  }
  return best;
}
