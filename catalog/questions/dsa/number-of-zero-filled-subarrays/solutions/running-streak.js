function zeroFilledSubarray(nums) {
  let ans = 0;
  let streak = 0;
  for (let i = 0; i < nums.length; i++) {
    if (nums[i] === 0) {
      streak++;
      ans += streak;
    } else {
      streak = 0;
    }
  }
  return ans;
}
