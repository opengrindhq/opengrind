function minimumDifference(nums, k) {
  let best = Infinity;
  let ors = [];  // distinct ORs of the parts ending at the current number, shortest part first
  for (const x of nums) {
    const longer = [x];  // x alone, then every earlier part with x added
    for (const v of ors) longer.push(v | x);
    ors = [];
    for (const w of longer) {
      // A longer part only gains bits, so equal values sit side by side.
      if (ors.length === 0 || w !== ors[ors.length - 1]) ors.push(w);
    }
    for (const w of ors) {
      const gap = Math.abs(k - w);
      best = Math.min(best, gap);
    }
  }
  return best;
}
