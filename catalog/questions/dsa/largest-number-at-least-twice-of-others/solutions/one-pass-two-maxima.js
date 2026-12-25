function dominantIndex(nums) {
  let largestIndex = 0;
  let largest = -1;
  let second = -1;
  for (let i = 0; i < nums.length; i++) {
    const value = nums[i];
    if (value > largest) {
      second = largest;
      largest = value;
      largestIndex = i;
    } else if (value > second) {
      second = value;
    }
  }
  const needed = 2 * second;
  return largest >= needed ? largestIndex : -1;
}
