function maxSubarraySum(nums, k) {
  const lowest = new Array(k).fill(Infinity);  // Infinity marks a leftover not seen yet
  lowest[0] = 0;
  let prefix = 0;
  let best = -Infinity;
  for (let position = 1; position <= nums.length; position++) {
    prefix += nums[position - 1];
    const leftover = position % k;
    if (lowest[leftover] !== Infinity) {
      best = Math.max(best, prefix - lowest[leftover]);
    }
    lowest[leftover] = Math.min(lowest[leftover], prefix);
  }
  return best;
}
