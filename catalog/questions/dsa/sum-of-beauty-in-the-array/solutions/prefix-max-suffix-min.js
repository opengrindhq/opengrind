function sumOfBeauties(nums) {
  const n = nums.length;
  // largest[i] is the largest value before index i.
  const largest = new Array(n);
  const smallest = new Array(n);
  let best = nums[0];
  for (let i = 0; i < n; i++) {
    largest[i] = best;
    best = Math.max(best, nums[i]);
  }
  // smallest[i] is the smallest value after index i.
  best = nums[n - 1];
  for (let i = n - 1; i >= 0; i--) {
    smallest[i] = best;
    best = Math.min(best, nums[i]);
  }

  let total = 0;
  for (let i = 1; i < n - 1; i++) {
    const x = nums[i];
    if (largest[i] < x && x < smallest[i]) {
      total += 2;
    } else if (nums[i - 1] < x && x < nums[i + 1]) {
      total += 1;
    }
  }
  return total;
}
