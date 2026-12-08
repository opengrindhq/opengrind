function countRisingQuadruplets(nums) {
  const n = nums.length;
  // above[u]: how many values above u still sit after the current position.
  const above = new Array(n + 1).fill(0);
  const still = new Array(n + 1).fill(1);
  still[0] = 0;
  still[nums[0]] = 0;
  let run = 0;
  for (let u = n; u >= 0; u--) {
    above[u] = run;
    run += still[u];
  }
  let total = 0;
  for (let k = 0; k < n; k++) {
    const v = nums[k];
    if (k >= 1) {
      for (let u = 0; u < v; u++) above[u]--;
    }
    if (k < 2) continue;
    let smallerBefore = 0;
    for (let j = 0; j < k; j++) {
      if (nums[j] > v) {
        total += smallerBefore * above[nums[j]];
      } else {
        smallerBefore++;
      }
    }
  }
  return total;
}
