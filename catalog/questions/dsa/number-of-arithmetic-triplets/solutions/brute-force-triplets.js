function arithmeticTriplets(nums, diff) {
  const n = nums.length;
  let count = 0;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      const gap = nums[j] - nums[i];
      if (gap === diff) {
        for (let k = j + 1; k < n; k++) {
          if (nums[k] - nums[j] === diff) {
            count++;
          }
        }
      }
    }
  }
  return count;
}
