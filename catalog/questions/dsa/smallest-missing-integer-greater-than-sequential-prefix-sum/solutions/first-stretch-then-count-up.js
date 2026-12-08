function missingInteger(nums) {
  let total = nums[0];
  for (let i = 1; i < nums.length; i++) {
    if (nums[i] !== nums[i - 1] + 1) {
      break;
    }
    total += nums[i];
  }
  const present = new Set(nums);
  let x = total;
  while (present.has(x)) {
    x++;
  }
  return x;
}
