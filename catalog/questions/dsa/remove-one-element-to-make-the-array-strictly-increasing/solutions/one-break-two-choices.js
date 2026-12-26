function canBeIncreasing(nums) {
  for (let i = 1; i < nums.length; i++) {
    const before = nums[i - 1];
    const after = nums[i];
    if (before >= after) {
      return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
    }
  }
  return true;
}

function strictlyIncreasingWithout(nums, skip) {
  let prev = null;
  for (let j = 0; j < nums.length; j++) {
    if (j === skip) {
      continue;
    }
    const value = nums[j];
    if (prev !== null && prev >= value) {
      return false;
    }
    prev = value;
  }
  return true;
}
