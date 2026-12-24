function minOperations(nums, x) {
  const total = nums.reduce((sum, v) => sum + v, 0);
  const target = total - x; // what stays must add up to this
  if (target < 0) return -1;

  let best = -1;
  let left = 0;
  let window = 0; // the sum of nums[left..right]
  for (let right = 0; right < nums.length; right++) {
    const value = nums[right];
    window += value;
    while (window > target) {
      const dropped = nums[left];
      window -= dropped;
      left++;
    }
    if (window === target) {
      const length = right - left + 1;
      best = Math.max(best, length);
    }
  }
  return best < 0 ? -1 : nums.length - best;
}
