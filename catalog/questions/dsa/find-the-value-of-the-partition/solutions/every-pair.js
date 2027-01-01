function findValueOfPartition(nums) {
  let best = Infinity;
  for (let i = 0; i < nums.length - 1; i++) {
    for (let j = i + 1; j < nums.length; j++) {
      const low = Math.min(nums[i], nums[j]);
      const high = Math.max(nums[i], nums[j]);
      const gap = high - low;
      best = Math.min(best, gap);
    }
  }
  return best;
}
