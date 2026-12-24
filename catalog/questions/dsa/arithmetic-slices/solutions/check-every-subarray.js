function numberOfArithmeticSlices(nums) {
  const n = nums.length;
  let count = 0;
  for (let start = 0; start < n - 2; start++) {
    for (let end = start + 2; end < n; end++) {
      const gap = nums[start + 1] - nums[start];
      let same = true;
      for (let k = start + 2; k <= end; k++) {
        const step = nums[k] - nums[k - 1];
        if (step !== gap) {
          same = false;
          break;
        }
      }
      if (same) {
        count++;
      }
    }
  }
  return count;
}
