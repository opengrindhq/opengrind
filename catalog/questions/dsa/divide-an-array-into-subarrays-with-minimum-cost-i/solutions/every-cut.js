function minimumCost(nums) {
  const n = nums.length;
  let best = Infinity;
  for (let i = 1; i < n - 1; i++) {      // where the second piece starts
    for (let j = i + 1; j < n; j++) {    // where the third piece starts
      const total = nums[0] + nums[i] + nums[j];
      best = Math.min(best, total);
    }
  }
  return best;
}
