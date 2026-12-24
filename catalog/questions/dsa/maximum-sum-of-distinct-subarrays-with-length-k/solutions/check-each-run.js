function maximumSubarraySum(nums, k) {
  let best = 0;
  for (let start = 0; start + k <= nums.length; start++) {
    const run = new Set();
    let total = 0;
    for (let i = start; i < start + k; i++) {
      run.add(nums[i]);
      total += nums[i];
    }
    const different = run.size;
    if (different === k) best = Math.max(best, total);
  }
  return best;
}
