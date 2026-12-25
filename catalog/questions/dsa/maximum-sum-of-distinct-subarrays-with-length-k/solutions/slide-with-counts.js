function maximumSubarraySum(nums, k) {
  // How many times each value appears in the window.
  const counts = new Map();
  let total = 0;
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    const value = nums[i];
    counts.set(value, (counts.get(value) || 0) + 1);
    total += value;
    if (i >= k) {
      // The window is k long again once the value that falls out is removed.
      const leaving = nums[i - k];
      total -= leaving;
      const left = counts.get(leaving) - 1;
      if (left === 0) counts.delete(leaving);
      else counts.set(leaving, left);
    }
    // The window is all different exactly when it holds k distinct values.
    if (counts.size === k) best = Math.max(best, total);
  }
  return best;
}
