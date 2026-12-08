function minimumIncompatibility(nums, k) {
  const n = nums.length;
  const m = n / k;
  const full = (1 << n) - 1;
  const INF = Infinity;
  // groups[low]: every group of m positions with no repeated value, filed under its first position.
  const groups = Array.from({ length: n }, () => []);
  for (let mask = 1; mask <= full; mask++) {
    let bits = 0;
    for (let x = mask; x; x &= x - 1) bits++;
    if (bits !== m) continue;
    let lo = Infinity;
    let hi = -Infinity;
    let repeat = false;
    for (let i = 0; i < n; i++) {
      if (!((mask >> i) & 1)) continue;
      for (let j = 0; j < i; j++)
        if (((mask >> j) & 1) && nums[j] === nums[i]) repeat = true;
      lo = Math.min(lo, nums[i]);
      hi = Math.max(hi, nums[i]);
    }
    if (!repeat) groups[31 - Math.clz32(mask & -mask)].push([mask, hi - lo]);
  }
  const best = new Array(full + 1).fill(INF);
  best[0] = 0;
  for (let used = 0; used < full; used++) {
    if (best[used] === INF) continue;
    const free = full ^ used;
    const low = 31 - Math.clz32(free & -free);
    for (const [mask, cost] of groups[low]) {
      if (mask & used) continue;
      best[used | mask] = Math.min(best[used | mask], best[used] + cost);
    }
  }
  return best[full] === INF ? -1 : best[full];
}
