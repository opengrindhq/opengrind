function largestInteger(nums, k) {
  const n = nums.length;
  if (k === n) return Math.max(...nums); // one window holds everything
  const copies = new Map();
  for (const value of nums) copies.set(value, (copies.get(value) || 0) + 1);
  // With k = 1 every position is in one window. Otherwise only the two ends are.
  const candidates = k === 1 ? nums : [nums[0], nums[n - 1]];
  let best = -1;
  for (const x of candidates) {
    if (copies.get(x) === 1 && x > best) best = x;
  }
  return best;
}
