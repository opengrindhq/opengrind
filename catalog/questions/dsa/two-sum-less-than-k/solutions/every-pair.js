function twoSumLessThanK(nums, k) {
  const n = nums.length;
  let best = -1;
  for (let i = 0; i < n - 1; i++) {
    for (let j = i + 1; j < n; j++) {
      const total = nums[i] + nums[j];
      if (total < k && total > best) {
        best = total;
      }
    }
  }
  return best;
}
