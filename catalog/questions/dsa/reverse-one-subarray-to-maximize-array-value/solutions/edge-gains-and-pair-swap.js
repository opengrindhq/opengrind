function maxValueAfterReverse(nums) {
  const n = nums.length;
  let base = 0;
  for (let i = 0; i + 1 < n; i++) base += Math.abs(nums[i] - nums[i + 1]);
  let gain = 0;
  for (let i = 0; i + 1 < n; i++) {
    // Reversing the prefix up to i joins nums[0] to nums[i + 1]; reversing the suffix from i + 1 joins nums[n - 1] to nums[i].
    gain = Math.max(gain, Math.abs(nums[0] - nums[i + 1]) - Math.abs(nums[i] - nums[i + 1]));
    gain = Math.max(gain, Math.abs(nums[n - 1] - nums[i]) - Math.abs(nums[i] - nums[i + 1]));
  }
  let low = Infinity;
  let high = -Infinity;
  for (let i = 0; i + 1 < n; i++) {
    low = Math.min(low, Math.max(nums[i], nums[i + 1]));
    high = Math.max(high, Math.min(nums[i], nums[i + 1]));
  }
  gain = Math.max(gain, 2 * (high - low));
  return base + gain;
}
