function numSubarrayBoundedMax(nums, left, right) {
  let total = 0, lastBlocker = -1, lastInside = -1;
  for (let i = 0; i < nums.length; i++) {
    if (nums[i] > right) lastBlocker = i;
    else if (nums[i] >= left) lastInside = i;
    total += Math.max(0, lastInside - lastBlocker);
  }
  return total;
}
