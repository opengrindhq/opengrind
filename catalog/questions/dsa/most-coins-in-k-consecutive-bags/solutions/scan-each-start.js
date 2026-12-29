function maximumCoins(coins, k) {
  const lefts = [1];
  for (const [start, end] of coins) lefts.push(start, Math.max(1, end - k + 1));

  let best = 0;
  for (const left of lefts) {
    const right = left + k - 1;
    const held = [];  // held[j]: the coins this run takes from stretch j
    for (const [start, end, count] of coins) {
      const shared = Math.min(right, end) - Math.max(left, start) + 1;
      held.push(count * Math.max(0, shared));
    }
    const total = held.reduce((sum, taken) => sum + taken, 0);
    best = Math.max(best, total);
  }
  return best;
}
