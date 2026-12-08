function findDifference(nums1, nums2) {
  const a = new Set(nums1);
  const b = new Set(nums2);
  const only1 = [...a].filter((x) => !b.has(x));
  const only2 = [...b].filter((x) => !a.has(x));
  return [only1, only2];
}
