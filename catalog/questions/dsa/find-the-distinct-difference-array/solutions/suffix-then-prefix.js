function distinctDifferenceArray(nums) {
  const n = nums.length;
  const suffix = new Array(n + 1).fill(0);
  const seen = new Set();
  for (let i = n - 1; i >= 0; i--) {
    seen.add(nums[i]);
    suffix[i] = seen.size;
  }
  const diff = [];
  const prefix = new Set();
  for (let i = 0; i < n; i++) {
    prefix.add(nums[i]);
    const left = prefix.size;
    const right = suffix[i + 1];
    const entry = left - right;
    diff.push(entry);
  }
  return diff;
}
