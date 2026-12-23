function minimizeArrayValue(nums) {
  let best = 0, total = 0;
  for (let size = 1; size <= nums.length; size++) {
    total += nums[size - 1];
    // The first `size` values keep this many units between them, so one must reach their average, rounded up.
    const needed = Math.floor((total + size - 1) / size);
    best = Math.max(best, needed);
  }
  return best;
}
