function findSubarrays(nums) {
  const sums = [];
  for (let i = 0; i + 1 < nums.length; i++) {
    sums.push(nums[i] + nums[i + 1]);
  }
  for (let i = 0; i < sums.length; i++) {
    for (let j = i + 1; j < sums.length; j++) {
      if (sums[i] === sums[j]) {
        return true;
      }
    }
  }
  return false;
}
