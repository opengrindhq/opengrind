function countBadPairs(nums) {
  const n = nums.length;
  const total = (n * (n - 1)) / 2;
  const seen = new Map(); // how many earlier positions had each key
  let good = 0;
  for (let i = 0; i < n; i++) {
    const value = nums[i];
    const key = value - i;
    const before = seen.get(key) || 0;
    good += before;
    seen.set(key, before + 1);
  }
  return total - good;
}
