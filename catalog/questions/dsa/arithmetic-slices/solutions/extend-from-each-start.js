function numberOfArithmeticSlices(nums) {
  const n = nums.length;
  let count = 0;
  for (let start = 0; start < n - 2; start++) {
    const gap = nums[start + 1] - nums[start];
    let found = 0;
    let end = start + 2;
    while (end < n && nums[end] - nums[end - 1] === gap) {
      found++;  // nums[start..end] keeps the gap all the way
      end++;
    }
    count += found;
  }
  return count;
}
