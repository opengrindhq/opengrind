function countQuadruplets(nums) {
  const pairSums = new Map();
  let total = 0;
  const n = nums.length;
  for (let c = 0; c < n; c++) {
    if (c >= 2) {
      const b = c - 1;
      for (let a = 0; a < b; a++) {
        const s = nums[a] + nums[b];
        pairSums.set(s, (pairSums.get(s) || 0) + 1);
      }
    }
    for (let d = c + 1; d < n; d++) {
      const need = nums[d] - nums[c];
      const found = pairSums.get(need) || 0;
      total += found;
    }
  }
  return total;
}
