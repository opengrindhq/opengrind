function minimumCost(nums) {
  const rest = nums.slice(1).sort((a, b) => a - b);
  const total = nums[0] + rest[0] + rest[1];
  return total;
}
