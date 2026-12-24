function maximumProduct(nums) {
  const n = nums.length;
  let best = -Infinity;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      for (let k = j + 1; k < n; k++) {
        const product = nums[i] * nums[j] * nums[k];
        best = Math.max(best, product);
      }
    }
  }
  return best;
}
