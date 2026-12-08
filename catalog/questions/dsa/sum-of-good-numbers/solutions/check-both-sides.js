function sumOfGoodNumbers(nums, k) {
  const n = nums.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    const beforeOk = i - k < 0 || nums[i] > nums[i - k];
    const afterOk = i + k >= n || nums[i] > nums[i + k];
    if (beforeOk && afterOk) total += nums[i];
  }
  return total;
}
