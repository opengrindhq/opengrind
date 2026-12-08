function longestAlternatingSubarray(nums, threshold) {
  let best = 0;
  let run = 0;
  for (let i = 0; i < nums.length; i++) {
    const x = nums[i];
    if (x > threshold) {
      run = 0;
    } else if (run > 0 && x % 2 !== nums[i - 1] % 2) {
      run++;
    } else if (x % 2 === 0) {
      run = 1;
    } else {
      run = 0;
    }
    best = Math.max(best, run);
  }
  return best;
}
