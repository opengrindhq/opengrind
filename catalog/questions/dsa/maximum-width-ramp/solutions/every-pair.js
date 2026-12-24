function maxWidthRamp(nums) {
  let best = 0;
  const n = nums.length;
  for (let p = 0; p < n; p++) {
    let widest = 0; // the widest ramp that starts at p
    for (let q = p + 1; q < n; q++) {
      if (nums[p] <= nums[q]) {
        widest = q - p;
      }
    }
    best = Math.max(best, widest);
  }
  return best;
}
