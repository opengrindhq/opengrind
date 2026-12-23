function longestSubarrayWithSum(nums, k) {
  let best = 0;
  for (let start = 0; start < nums.length; start++) {
    let total = 0;
    for (let end = start; end < nums.length; end++) {
      total += nums[end]; // the sum of the run from start to end
      if (total === k) {
        const length = end - start + 1;
        best = Math.max(best, length);
      }
    }
  }
  return best;
}
