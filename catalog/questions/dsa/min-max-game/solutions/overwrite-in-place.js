function minMaxGame(nums) {
  let pairs = nums.length;
  while (pairs > 1) {
    pairs /= 2;
    for (let i = 0; i < pairs; i++) {
      const left = nums[2 * i], right = nums[2 * i + 1];
      const parity = i % 2;
      nums[i] = parity === 0 ? Math.min(left, right) : Math.max(left, right);
    }
  }
  return nums[0];
}
