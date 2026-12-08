function canBeIncreasing(nums) {
  for (let i = 1; i < nums.length; i++) {
    if (nums[i - 1] >= nums[i]) {
      return strictlyIncreasingWithout(nums, i - 1) || strictlyIncreasingWithout(nums, i);
    }
  }
  return true;
}

function strictlyIncreasingWithout(nums, skip) {
  let prev = null;
  for (let i = 0; i < nums.length; i++) {
    if (i === skip) {
      continue;
    }
    if (prev !== null && prev >= nums[i]) {
      return false;
    }
    prev = nums[i];
  }
  return true;
}
