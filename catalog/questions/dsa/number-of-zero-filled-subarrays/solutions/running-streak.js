function zeroFilledSubarray(nums) {
  let ans = 0;
  let streak = 0;
  for (const x of nums) {
    if (x === 0) {
      streak++;
      ans += streak;
    } else {
      streak = 0;
    }
  }
  return ans;
}
