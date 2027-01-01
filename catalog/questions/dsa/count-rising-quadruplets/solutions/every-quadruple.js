function countRisingQuadruplets(nums) {
  // Try every group of four positions and check the pattern.
  const n = nums.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    for (let j = i + 1; j < n; j++) {
      for (let k = j + 1; k < n; k++) {
        for (let l = k + 1; l < n; l++) {
          const first = nums[i], second = nums[j], third = nums[k], last = nums[l];
          if (first < third && third < second && second < last) total++;
        }
      }
    }
  }
  return total;
}
