function increasingTriplet(nums) {
  const n = nums.length;
  const smallestBefore = new Array(n);
  let low = nums[0];
  for (let j = 0; j < n; j++) {
    smallestBefore[j] = low;
    low = Math.min(low, nums[j]);
  }
  let largestAfter = nums[n - 1];
  for (let j = n - 1; j >= 0; j--) {
    if (smallestBefore[j] < nums[j] && nums[j] < largestAfter) return true;
    largestAfter = Math.max(largestAfter, nums[j]);
  }
  return false;
}
