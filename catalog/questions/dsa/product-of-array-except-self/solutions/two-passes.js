function productExceptSelf(nums) {
  const n = nums.length;
  const answer = new Array(n).fill(1);
  let running = 1;
  for (let i = 0; i < n; i++) {
    answer[i] = running;
    running *= nums[i];
  }
  running = 1;
  for (let i = n - 1; i >= 0; i--) {
    answer[i] *= running;
    running *= nums[i];
  }
  return answer;
}
