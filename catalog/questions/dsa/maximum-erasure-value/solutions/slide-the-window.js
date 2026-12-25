function maximumUniqueSubarray(nums) {
  const inside = new Set();
  let left = 0;
  let total = 0;
  let best = 0;
  for (let right = 0; right < nums.length; right++) {
    const x = nums[right];
    // Drop values from the front until the old copy of x is gone.
    while (inside.has(x)) {
      const gone = nums[left];
      inside.delete(gone);
      total -= gone;
      left++;
    }
    inside.add(x);
    total += x;
    best = Math.max(best, total);
  }
  return best;
}
