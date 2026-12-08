function minimumDifference(nums, k) {
  let best = Infinity;
  let ors = [];  // distinct ORs of the parts ending here, shortest part first
  for (const x of nums) {
    const next = [x];
    for (const v of ors) {
      const w = v | x;
      if (w !== next[next.length - 1]) {
        next.push(w);
      }
    }
    ors = next;
    for (const w of ors) {
      best = Math.min(best, Math.abs(k - w));
    }
  }
  return best;
}
