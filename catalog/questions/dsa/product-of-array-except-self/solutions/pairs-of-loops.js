function productExceptSelf(nums) {
  const n = nums.length;
  const answer = [];
  for (let i = 0; i < n; i++) {
    let product = 1;
    for (let j = 0; j < n; j++) {
      if (j !== i) {
        product *= nums[j];
      }
    }
    answer.push(product);
  }
  return answer;
}
