function findLengthOfLCIS(nums) {
  let best = 1;
  let run = 1;
  for (let i = 1; i < nums.length; i++) {
    const before = nums[i - 1];
    const value = nums[i];
    if (value > before) {
      run++;
    } else {
      run = 1;
    }
    best = Math.max(best, run);
  }
  return best;
}
