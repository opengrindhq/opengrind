function minimumIncrements(nums, target) {
  const k = target.length;
  const full = (1 << k) - 1;
  const INF = Infinity;
  const gcd = (a, b) => {
    while (b !== 0) {
      [a, b] = [b, a % b];
    }
    return a;
  };
  const lcmOf = new Array(full + 1).fill(1);
  for (let group = 1; group <= full; group++) {
    const rest = group & (group - 1);
    const low = 31 - Math.clz32(group & -group);
    const a = lcmOf[rest];
    const t = target[low];
    lcmOf[group] = (a / gcd(a, t)) * t;
  }
  let best = new Array(full + 1).fill(INF);
  best[0] = 0;
  for (const value of nums) {
    const cost = lcmOf.map((m) => (m - (value % m)) % m);
    const upcoming = best.slice();
    for (let served = 0; served <= full; served++) {
      if (best[served] === INF) continue;
      const freeBits = full ^ served;
      for (let group = freeBits; group > 0; group = (group - 1) & freeBits) {
        const covered = served | group;
        const total = best[served] + cost[group];
        const kept = Math.min(upcoming[covered], total);
        upcoming[covered] = kept;
      }
    }
    best = upcoming;
  }
  return best[full];
}
