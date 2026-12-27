function hasIncreasingSubarrays(nums, k) {
  const n = nums.length;
  const stretch = new Array(n).fill(1); // how many values the rising stretch ending at each index holds
  for (let i = 1; i < n; i++) {
    if (nums[i] > nums[i - 1]) stretch[i] = stretch[i - 1] + 1;
  }
  for (let a = 0; a + 2 * k <= n; a++) {
    const first = stretch[a + k - 1];
    const second = stretch[a + 2 * k - 1];
    if (first >= k && second >= k) return true;
  }
  return false;
}
