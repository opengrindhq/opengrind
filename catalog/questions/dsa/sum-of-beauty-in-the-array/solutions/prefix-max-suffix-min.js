function sumOfBeauties(nums) {
  const n = nums.length;
  // largest[i] is the largest value before index i. Slot 0 is never used.
  const largest = new Array(n);
  let high = nums[0];
  for (let i = 0; i < n; i++) {
    largest[i] = high;
    high = Math.max(high, nums[i]);
  }
  // smallest[j] is the smallest value after index j. The last slot is never used.
  const smallest = new Array(n);
  let low = nums[n - 1];
  for (let j = n - 1; j >= 0; j--) {
    smallest[j] = low;
    low = Math.min(low, nums[j]);
  }

  let total = 0;
  for (let k = 1; k < n - 1; k++) {
    const x = nums[k];
    let score = 0;
    if (largest[k] < x && x < smallest[k]) {
      score = 2;
    } else if (nums[k - 1] < x && x < nums[k + 1]) {
      score = 1;
    }
    total += score;
  }
  return total;
}
