function minimumDifference(nums, k) {
  let best = Infinity;
  const n = nums.length;
  for (let left = 0; left < n; left++) {
    let cur = 0;
    for (let right = left; right < n; right++) {
      cur |= nums[right];  // the OR of the part from left to right
      const gap = Math.abs(k - cur);
      best = Math.min(best, gap);
    }
  }
  return best;
}
