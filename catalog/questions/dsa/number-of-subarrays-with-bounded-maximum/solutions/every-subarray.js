function numSubarrayBoundedMax(nums, left, right) {
  let total = 0;
  for (let start = 0; start < nums.length; start++) {
    let largest = -1;
    for (let end = start; end < nums.length; end++) {
      largest = Math.max(largest, nums[end]);
      if (left <= largest && largest <= right) total++;
    }
  }
  return total;
}
