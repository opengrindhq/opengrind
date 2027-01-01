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
    const third = nums[k];
    if (k >= 1) {
      // Position k is no longer after the third position, so its value leaves the counts.
      for (let u = 0; u < third; u++) above[u]--;
    }
    if (k < 2) continue;
    let smallerBefore = 0;
    for (let j = 0; j < k; j++) {
      const second = nums[j];
      if (second > third) {
        const biggerAfter = above[second];
        const groups = smallerBefore * biggerAfter;
        total += groups;
      } else {
        smallerBefore++;
      }
    }
  }
  return total;
}
