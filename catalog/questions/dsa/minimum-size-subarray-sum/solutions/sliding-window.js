function minSubArrayLen(target, nums) {
  let best = nums.length + 1;
  let left = 0;
  let total = 0;
  for (let right = 0; right < nums.length; right++) {
    const value = nums[right];
    total += value;
    while (total >= target) {
      const length = right - left + 1;
      best = Math.min(best, length);
      const dropped = nums[left];
      left++;
      total -= dropped;
    }
  }
  return best <= nums.length ? best : 0;
}
