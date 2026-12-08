function searchRange(nums, target) {
  const firstAtLeast = (x) => {
    let lo = 0, hi = nums.length;
    while (lo < hi) {
      const mid = (lo + hi) >> 1;
      if (nums[mid] < x) lo = mid + 1;
      else hi = mid;
    }
    return lo;
  };
  const start = firstAtLeast(target);
  if (start === nums.length || nums[start] !== target) return [-1, -1];
  return [start, firstAtLeast(target + 1) - 1];
}
