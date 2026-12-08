function maximumUniqueSubarray(nums) {
  const inside = new Set();
  let left = 0;
  let total = 0;
  let best = 0;
  for (const x of nums) {
    while (inside.has(x)) {
      inside.delete(nums[left]);
      total -= nums[left];
      left++;
    }
    inside.add(x);
    total += x;
    best = Math.max(best, total);
  }
  return best;
}
