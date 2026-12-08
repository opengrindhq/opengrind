function maximumGap(nums) {
  const n = nums.length;
  if (n < 2) return 0;
  let lo = Infinity;
  let hi = -Infinity;
  for (const x of nums) {
    if (x < lo) lo = x;
    if (x > hi) hi = x;
  }
  if (lo === hi) return 0;
  const size = Math.floor((hi - lo + n - 2) / (n - 1));
  const count = Math.floor((hi - lo) / size) + 1;
  const lows = new Array(count).fill(null);
  const highs = new Array(count).fill(null);
  for (const x of nums) {
    const b = Math.floor((x - lo) / size);
    if (lows[b] === null) {
      lows[b] = x;
      highs[b] = x;
    } else {
      lows[b] = Math.min(lows[b], x);
      highs[b] = Math.max(highs[b], x);
    }
  }
  let best = 0;
  let prev = null;
  for (let b = 0; b < count; b++) {
    if (lows[b] === null) continue;
    if (prev !== null) best = Math.max(best, lows[b] - prev);
    prev = highs[b];
  }
  return best;
}
