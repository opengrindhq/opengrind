function findSubarrays(nums) {
  const seen = new Set();
  for (let i = 0; i + 1 < nums.length; i++) {
    const left = nums[i];
    const right = nums[i + 1];
    const total = left + right;
    if (seen.has(total)) {
      return true;
    }
    seen.add(total);
  }
  return false;
}
