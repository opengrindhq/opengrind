function find132pattern(nums) {
  let low = Infinity; // the smallest value before j
  const n = nums.length;
  for (let j = 0; j < n; j++) {
    const high = nums[j];
    for (let k = j + 1; k < n; k++) {
      if (low < nums[k] && nums[k] < high) {
        return true;
      }
    }
    low = Math.min(low, high);
  }
  return false;
}
