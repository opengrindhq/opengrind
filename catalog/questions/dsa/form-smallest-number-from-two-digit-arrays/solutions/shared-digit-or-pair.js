function minNumber(nums1, nums2) {
  const inFirst = new Set(nums1);
  const inSecond = new Set(nums2);
  for (let d = 1; d <= 9; d++) {
    if (inFirst.has(d) && inSecond.has(d)) return d;
  }
  const a = Math.min(...nums1);
  const b = Math.min(...nums2);
  return Math.min(a, b) * 10 + Math.max(a, b);
}
