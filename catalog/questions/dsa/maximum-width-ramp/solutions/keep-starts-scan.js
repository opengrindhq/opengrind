function maxWidthRamp(nums) {
  const starts = [];
  for (let i = 0; i < nums.length; i++) {
    if (starts.length === 0 || nums[i] < nums[starts[starts.length - 1]]) {
      starts.push(i);
    }
  }
  let best = 0;
  for (let j = nums.length - 1; j >= 0; j--) {
    while (starts.length > 0 && nums[starts[starts.length - 1]] <= nums[j]) {
      best = Math.max(best, j - starts.pop());
    }
  }
  return best;
}
