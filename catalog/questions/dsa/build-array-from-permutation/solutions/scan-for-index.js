function buildArray(nums) {
  const n = nums.length;
  const ans = [];
  for (let i = 0; i < n; i++) {
    const named = nums[i];
    for (let j = 0; j < n; j++) {
      if (j === named) {
        ans.push(nums[j]);
        break;
      }
    }
  }
  return ans;
}
