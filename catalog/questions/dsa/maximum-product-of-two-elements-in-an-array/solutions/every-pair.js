function maxProduct(nums) {
  let best = 0;
  for (let i = 0; i < nums.length; i++) {
    for (let j = i + 1; j < nums.length; j++) {
      const a = nums[i] - 1;
      const b = nums[j] - 1;
      const product = a * b;
      best = Math.max(best, product);
    }
  }
  return best;
}
