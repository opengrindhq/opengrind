function maxSubarraySum(nums, k) {
  const n = nums.length;
  const prefix = [0];
  for (const x of nums) prefix.push(prefix[prefix.length - 1] + x);
  let best = -Infinity;
  for (let start = 0; start < n; start++) {
    for (let end = start + k; end <= n; end += k) {
      const total = prefix[end] - prefix[start];
      best = Math.max(best, total);
    }
  }
  return best;
}
