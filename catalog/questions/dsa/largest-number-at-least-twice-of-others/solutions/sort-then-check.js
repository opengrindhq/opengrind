function dominantIndex(nums) {
  const ordered = [...nums].sort((a, b) => a - b);
  const n = ordered.length;
  const largest = ordered[n - 1];
  const second = ordered[n - 2];
  const needed = 2 * second;
  if (largest < needed) return -1;
  return nums.indexOf(largest);
}
