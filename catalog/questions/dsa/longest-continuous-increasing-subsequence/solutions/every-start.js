function findLengthOfLCIS(nums) {
  let best = 1;
  for (let start = 0; start < nums.length; start++) {
    let end = start + 1;
    while (end < nums.length && nums[end] > nums[end - 1]) {
      end++;
    }
    const length = end - start;
    best = Math.max(best, length);
  }
  return best;
}
