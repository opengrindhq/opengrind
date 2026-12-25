function getMaximumGenerated(n) {
  if (n === 0) return 0;
  const values = new Array(n + 1).fill(0);
  values[1] = 1;
  let best = 1;
  for (let k = 2; k <= n; k++) {
    const half = Math.floor(k / 2);
    if (k % 2 === 0) {
      values[k] = values[half];
    } else {
      const after = half + 1;
      values[k] = values[half] + values[after];
    }
    best = Math.max(best, values[k]);
  }
  return best;
}
