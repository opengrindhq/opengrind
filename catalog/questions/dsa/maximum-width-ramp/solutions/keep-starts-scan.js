function maxWidthRamp(nums) {
  const starts = [];
  for (let p = 0; p < nums.length; p++) {
    // A position is a useful start only if it is lower than everything before it.
    if (starts.length === 0 || nums[p] < nums[starts[starts.length - 1]]) {
      starts.push(p);
    }
  }
  let best = 0;
  for (let q = nums.length - 1; q >= 0; q--) {
    while (starts.length > 0 && nums[starts[starts.length - 1]] <= nums[q]) {
      const start = starts.pop(); // every later q is closer to it, so it is done
      const spread = q - start;
      best = Math.max(best, spread);
    }
  }
  return best;
}
