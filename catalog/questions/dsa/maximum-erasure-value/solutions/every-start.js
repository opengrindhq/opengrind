function maximumUniqueSubarray(nums) {
  let best = 0;
  const n = nums.length;
  for (let start = 0; start < n; start++) {
    const seen = new Set();
    let total = 0;
    for (let end = start; end < n; end++) {
      if (seen.has(nums[end])) {
        break; // every longer run from this start holds both copies too
      }
      seen.add(nums[end]);
      total += nums[end];
      best = Math.max(best, total);
    }
  }
  return best;
}
