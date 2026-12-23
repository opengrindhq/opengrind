function searchRange(nums, target) {
  const firstAtLeast = (x) => {
    let lo = 0, hi = nums.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      const value = nums[mid];
      if (value < x) lo = mid + 1; // mid and everything before it are below x
      else hi = mid; // mid and everything after it are at least x
    }
    return lo;
  };
  const start = firstAtLeast(target);
  if (start === nums.length || nums[start] !== target) return [-1, -1];
  const end = firstAtLeast(target + 1) - 1;
  return [start, end];
}
