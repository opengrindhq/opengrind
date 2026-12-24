function increasingTriplet(nums) {
  const n = nums.length;
  for (let j = 1; j < n - 1; j++) {
    let smallerBefore = false;
    for (let i = 0; i < j && !smallerBefore; i++) smallerBefore = nums[i] < nums[j];
    let largerAfter = false;
    for (let k = j + 1; k < n && !largerAfter; k++) largerAfter = nums[k] > nums[j];
    if (smallerBefore && largerAfter) return true;
  }
  return false;
}
