function maxSubsequence(nums, k) {
  const order = nums.map((_, i) => i).sort((a, b) => nums[b] - nums[a]);
  const keep = order.slice(0, k).sort((a, b) => a - b);
  return keep.map((i) => nums[i]);
}
