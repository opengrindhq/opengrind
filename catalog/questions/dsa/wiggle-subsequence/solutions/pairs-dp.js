function wiggleMaxLength(nums) {
  const n = nums.length;
  // The longest zigzag ending at nums[i], with a rise last and with a fall last. Alone, a value is 1.
  const up = new Array(n).fill(1);
  const down = new Array(n).fill(1);
  for (let i = 0; i < n; i++) {
    for (let j = 0; j < i; j++) {
      if (nums[i] > nums[j]) {
        up[i] = Math.max(up[i], down[j] + 1);
      } else if (nums[i] < nums[j]) {
        down[i] = Math.max(down[i], up[j] + 1);
      }
    }
  }
  return Math.max(...up, ...down);
}
