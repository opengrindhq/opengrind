function findShortestSubArray(nums) {
  const first = new Map();
  const last = new Map();
  const count = new Map();
  nums.forEach((x, i) => {
    if (!first.has(x)) first.set(x, i);
    last.set(x, i);
    const copies = (count.get(x) || 0) + 1;
    count.set(x, copies);
  });
  let top = 0;
  for (const copies of count.values()) top = Math.max(top, copies);
  let best = nums.length;
  for (const [value, copies] of count) {
    const start = first.get(value);
    const end = last.get(value);
    const length = end - start + 1;
    if (copies === top) best = Math.min(best, length);
  }
  return best;
}
