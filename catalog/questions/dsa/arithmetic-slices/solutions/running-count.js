function numberOfArithmeticSlices(nums) {
  let total = 0;
  let run = 0;  // how many arithmetic parts end at the current value
  for (let i = 2; i < nums.length; i++) {
    const before = nums[i - 1] - nums[i - 2];
    const gap = nums[i] - nums[i - 1];
    if (gap === before) {
      // Every part that ended at the previous value takes in this one, and the last three values are a new part.
      run++;
      total += run;
    } else {
      run = 0;
    }
  }
  return total;
}
