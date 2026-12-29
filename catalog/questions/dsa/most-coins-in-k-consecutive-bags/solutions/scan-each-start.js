function maximumCoins(coins, k) {
  const lefts = [1];
  for (const [start, end] of coins) lefts.push(start, Math.max(1, end - k + 1));

  let best = 0;
  for (const left of lefts) {
    const right = left + k - 1;
    let total = 0;
    for (const [start, end, count] of coins) {
      const shared = Math.min(right, end) - Math.max(left, start) + 1;
      if (shared > 0) total += count * shared;
    }
    best = Math.max(best, total);
  }
  return best;
}
