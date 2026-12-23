function longestOnes(nums, k) {
  let best = 0, left = 0, zeros = 0;
  for (let right = 0; right < nums.length; right++) {
    const value = nums[right];
    if (value === 0) zeros++;
    while (zeros > k) {
      if (nums[left] === 0) zeros--;
      left++;
    }
    const length = right - left + 1;
    best = Math.max(best, length);
  }
  return best;
}
