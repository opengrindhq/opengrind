function buildArray(nums) {
  const ans = [];
  for (let i = 0; i < nums.length; i++) {
    const named = nums[i];
    ans.push(nums[named]);
  }
  return ans;
}
