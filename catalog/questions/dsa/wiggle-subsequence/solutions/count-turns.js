function wiggleMaxLength(nums) {
  // The longest zigzag so far with a rise last, with a fall last, and of either kind.
  let up = 1;
  let down = 1;
  let longest = 1;
  for (let i = 1; i < nums.length; i++) {
    const before = nums[i - 1];
    const now = nums[i];
    if (now > before) {
      up = down + 1;
    } else if (now < before) {
      down = up + 1;
    }
    longest = Math.max(up, down);
  }
  return longest;
}
