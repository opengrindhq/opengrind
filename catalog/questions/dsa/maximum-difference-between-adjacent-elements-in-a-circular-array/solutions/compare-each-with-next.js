function maxAdjacentDistance(nums) {
  const n = nums.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    best = Math.max(best, Math.abs(nums[i] - nums[(i + 1) % n]));
  }
  return best;
}
