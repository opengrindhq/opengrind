function productExceptSelf(nums) {
  const n = nums.length;
  const prefix = new Array(n).fill(1);
  const suffix = new Array(n).fill(1);
  for (let i = 1; i < n; i++) {
    const j = i - 1;
    prefix[i] = prefix[j] * nums[j];
  }
  for (let i = n - 2; i >= 0; i--) {
    const j = i + 1;
    suffix[i] = suffix[j] * nums[j];
  }
  const answer = new Array(n).fill(1);
  for (let i = 0; i < n; i++) {
    answer[i] = prefix[i] * suffix[i];
  }
  return answer;
}
