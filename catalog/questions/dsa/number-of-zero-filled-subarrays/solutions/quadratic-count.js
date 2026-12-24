function zeroFilledSubarray(nums) {
  const n = nums.length;
  let ans = 0;
  for (let i = 0; i < n; i++) {
    let found = 0;
    for (let j = i; j < n; j++) {
      if (nums[j] !== 0) {
        break;
      }
      found++;
    }
    ans += found;
  }
  return ans;
}
