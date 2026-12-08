function maximumCoins(coins, k) {
  const segs = coins.map((c) => [c[0], c[1], c[2]]).sort((p, q) => p[0] - q[0]);
  const n = segs.length;
  const full = [0];
  for (const [a, b, c] of segs) full.push(full[full.length - 1] + c * (b - a + 1));

  const upTo = (x) => {
    let lo = 0;
    let hi = n - 1;
    let j = -1;
    while (lo <= hi) {
      const mid = (lo + hi) >> 1;
      if (segs[mid][0] <= x) {
        j = mid;
        lo = mid + 1;
      } else {
        hi = mid - 1;
      }
    }
    if (j < 0) return 0;
    return full[j] + segs[j][2] * (Math.min(x, segs[j][1]) - segs[j][0] + 1);
  };

  const starts = [1];
  for (const [a, b] of segs) starts.push(a, Math.max(1, b + 1 - k));
  let best = 0;
  for (const s of starts) best = Math.max(best, upTo(s + k - 1) - upTo(s - 1));
  return best;
}
