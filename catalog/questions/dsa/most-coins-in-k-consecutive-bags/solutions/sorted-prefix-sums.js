function maximumCoins(coins, k) {
  const stretches = [...coins].sort((p, q) => p[0] - q[0]);
  const full = [0]; // full[j]: all the coins in the first j stretches
  const lefts = [1];
  for (const [start, end, count] of stretches) {
    const held = count * (end - start + 1);
    full.push(full[full.length - 1] + held);
    const ending = Math.max(1, end - k + 1);
    lefts.push(start, ending);
  }

  const coinsUpTo = (bag) => {
    let lo = 0;
    let hi = stretches.length - 1;
    let j = -1; // the last stretch that starts by this bag
    while (lo <= hi) {
      const mid = (lo + hi) >> 1;
      if (stretches[mid][0] <= bag) {
        j = mid;
        lo = mid + 1;
      } else {
        hi = mid - 1;
      }
    }
    if (j < 0) return 0;
    const [first, last, each] = stretches[j];
    return full[j] + each * (Math.min(bag, last) - first + 1);
  };

  let best = 0;
  for (const left of lefts) {
    const right = left + k - 1;
    const through = coinsUpTo(right);
    const before = coinsUpTo(left - 1);
    const total = through - before;
    best = Math.max(best, total);
  }
  return best;
}
