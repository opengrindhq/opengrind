function dominantIndex(nums) {
  let largestIndex = 0;
  let largest = -1;
  let second = -1;
  for (let i = 0; i < nums.length; i++) {
    if (nums[i] > largest) {
      second = largest;
      largest = nums[i];
      largestIndex = i;
    } else if (nums[i] > second) {
      second = nums[i];
    }
  }
  return largest >= 2 * second ? largestIndex : -1;
}
