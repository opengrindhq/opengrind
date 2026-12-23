function longestSubarrayWithSum(nums, k) {
  const first = new Map([[0, -1]]); // each running total, with the first position it appeared at
  let total = 0;
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    total += nums[i];
    const need = total - k; // the total just before a run that ends here and sums to k
    const before = first.has(need) ? first.get(need) : i; // not seen: i itself, so the length is 0
    const length = i - before;
    best = Math.max(best, length);
    if (!first.has(total)) first.set(total, i); // keep the first position, never a later one
  }
  return best;
}
