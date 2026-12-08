function longestSubarrayWithSum(nums, k) {
  const firstSeen = new Map([[0, -1]]);
  let total = 0;
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    total += nums[i];
    if (firstSeen.has(total - k)) best = Math.max(best, i - firstSeen.get(total - k));
    if (!firstSeen.has(total)) firstSeen.set(total, i);
  }
  return best;
}
