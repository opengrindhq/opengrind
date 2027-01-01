function maxAdjacentDistance(nums) {
  const n = nums.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    const j = (i + 1) % n; // the last position wraps around to the first
    const gap = Math.abs(nums[i] - nums[j]);
    best = Math.max(best, gap);
  }
  return best;
}
