function maxSubarraySum(nums, k) {
  const lowest = new Array(k).fill(Infinity);  // Infinity marks a leftover not seen yet
  lowest[0] = 0;
  let prefix = 0;
  let best = -Infinity;
  for (let position = 1; position <= nums.length; position++) {
    prefix += nums[position - 1];
    const leftover = position % k;
    const before = lowest[leftover];
    if (before !== Infinity) {
      const total = prefix - before;  // the best piece that ends here
      best = Math.max(best, total);
    }
    lowest[leftover] = Math.min(before, prefix);
  }
  return best;
}
