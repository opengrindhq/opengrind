function minLengthAfterRemovals(nums) {
  const n = nums.length;
  // The array is sorted, so equal values sit side by side.
  let most = 1;
  let run = 1;
  for (let i = 1; i < n; i++) {
    run = nums[i] === nums[i - 1] ? run + 1 : 1;
    most = Math.max(most, run);
  }
  if (2 * most > n) return 2 * most - n;
  return n % 2;
}
