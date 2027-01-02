function sumOfGoodNumbers(nums, k) {
  const n = nums.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    const before = i - k;
    const after = i + k;
    const beforeOk = before < 0 || nums[i] > nums[before];
    const afterOk = after >= n || nums[i] > nums[after];
    if (beforeOk && afterOk) total += nums[i];
  }
  return total;
}
