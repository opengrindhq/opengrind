function minCostToLevel(nums, cost1, cost2) {
  const n = nums.length;
  let low = Infinity;
  let high = -Infinity;
  let total = 0;
  for (const v of nums) {
    low = Math.min(low, v);
    high = Math.max(high, v);
    total += v;
  }
  const levels = new Set([high, high + 1, high + 2]);
  if (n >= 3) {
    // the first level where the lowest value needs no more than all the others together
    const boundary = Math.max(high, Math.ceil((total - 2 * low) / (n - 2)));
    for (let level = boundary - 1; level <= boundary + 2; level++) levels.add(level);
  }

  let best = null;
  for (const level of [...levels].sort((a, b) => a - b)) {
    if (level < high) continue;
    const need = n * level - total;
    const biggest = level - low;
    const rest = need - biggest;
    const pairs = cost2 < 2 * cost1 ? Math.min(Math.floor(need / 2), rest) : 0;
    const singles = need - 2 * pairs;
    // the price can pass 2^53, so it is worked out in BigInt
    const price = BigInt(pairs) * BigInt(cost2) + BigInt(singles) * BigInt(cost1);
    if (best === null || price < best) best = price;
  }
  return Number(best % 1000000007n);
}
