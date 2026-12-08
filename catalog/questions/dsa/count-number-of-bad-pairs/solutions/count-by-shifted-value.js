function countBadPairs(nums) {
  const seen = new Map(); // how many earlier positions had each value of nums[i] - i
  let good = 0;
  for (let i = 0; i < nums.length; i++) {
    const key = nums[i] - i;
    const before = seen.get(key) || 0;
    good += before;
    seen.set(key, before + 1);
  }
  const n = nums.length;
  return (n * (n - 1)) / 2 - good;
}
