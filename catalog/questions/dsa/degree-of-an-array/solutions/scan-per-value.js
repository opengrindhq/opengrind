function findShortestSubArray(nums) {
  const countOf = (x) => {
    let count = 0;
    for (const num of nums) {
      if (num === x) count++;
    }
    return count;
  };
  const values = new Set(nums);
  let top = 0;
  for (const x of values) top = Math.max(top, countOf(x));
  let best = nums.length;
  for (const value of values) {
    const copies = countOf(value);
    if (copies === top) {
      const first = nums.indexOf(value);
      const last = nums.lastIndexOf(value);
      const length = last - first + 1;
      best = Math.min(best, length);
    }
  }
  return best;
}
