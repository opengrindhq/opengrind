function minimumCost(nums) {
  let lowest = Infinity, second = Infinity;
  for (let i = 1; i < nums.length; i++) {
    const value = nums[i];
    if (value < lowest) {
      second = lowest;
      lowest = value;
    } else if (value < second) {
      second = value;
    }
  }
  const total = nums[0] + lowest + second;
  return total;
}
