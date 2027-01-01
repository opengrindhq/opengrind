function countSubarrays(nums) {
  let count = 0;
  for (let i = 0; i + 2 < nums.length; i++) {
    const first = nums[i], middle = nums[i + 1], third = nums[i + 2];
    const ends = first + third;
    const doubled = 2 * ends;
    if (doubled === middle) count++;
  }
  return count;
}
