function findShortestSubArray(nums) {
  const first = new Map();
  const last = new Map();
  const count = new Map();
  nums.forEach((x, i) => {
    if (!first.has(x)) first.set(x, i);
    last.set(x, i);
    count.set(x, (count.get(x) || 0) + 1);
  });
  let top = 0;
  for (const c of count.values()) top = Math.max(top, c);
  let best = nums.length;
  for (const [x, c] of count) {
    if (c === top) best = Math.min(best, last.get(x) - first.get(x) + 1);
  }
  return best;
}
