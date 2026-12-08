function maxDistinctElements(nums, k) {
  const values = [...nums].sort((a, b) => a - b);
  let last = -Infinity;
  let count = 0;
  for (const x of values) {
    const spot = Math.max(x - k, last + 1);
    if (spot <= x + k) {
      count++;
      last = spot;
    }
  }
  return count;
}
