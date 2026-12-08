function findSubarrays(nums) {
  const seen = new Set();
  for (let i = 0; i + 1 < nums.length; i++) {
    const total = nums[i] + nums[i + 1];
    if (seen.has(total)) {
      return true;
    }
    seen.add(total);
  }
  return false;
}
