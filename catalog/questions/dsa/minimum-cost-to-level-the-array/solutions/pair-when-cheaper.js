function minCostToLevel(nums, cost1, cost2) {
  let low = Infinity;
  let high = -Infinity;
  let sum = 0;
  for (const v of nums) {
    low = Math.min(low, v);
    high = Math.max(high, v);
    sum += v;
  }
  const n = BigInt(nums.length);
  const total = BigInt(sum);
  const lo = BigInt(low);
  const hi = BigInt(high);
  const c1 = BigInt(cost1);
  const c2 = BigInt(cost2);
  const levelCost = (target) => {
    const need = n * target - total;
    if (c2 >= 2n * c1) return need * c1;
    const half = need / 2n;
    const cap = need - (target - lo);
    const pairs = half < cap ? half : cap;
    return need * c1 - pairs * (2n * c1 - c2);
  };
  const targets = [hi, hi + 1n, hi + 2n];
  if (nums.length >= 3) {
    const k = total - 2n * lo;
    const d = BigInt(nums.length - 2);
    const ceil = k >= 0n ? (k + d - 1n) / d : k / d;
    const boundary = ceil > hi ? ceil : hi;
    for (let t = boundary - 1n; t <= boundary + 2n; t++) targets.push(t);
  }
  let best = null;
  for (const t of targets) {
    if (t >= hi) {
      const c = levelCost(t);
      if (best === null || c < best) best = c;
    }
  }
  return Number(best % 1000000007n);
}
