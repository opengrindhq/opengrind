function countQuadruplets(nums) {
  const n = nums.length;
  let total = 0;
  for (let a = 0; a < n; a++) {
    for (let b = a + 1; b < n; b++) {
      for (let c = b + 1; c < n; c++) {
        for (let d = c + 1; d < n; d++) {
          const firstThree = nums[a] + nums[b] + nums[c];
          if (firstThree === nums[d]) total++;
        }
      }
    }
  }
  return total;
}
