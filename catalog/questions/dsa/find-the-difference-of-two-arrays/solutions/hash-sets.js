function findDifference(nums1, nums2) {
  const first = new Set(nums1); // each value once
  const second = new Set(nums2);
  const only1 = [];
  const only2 = [];
  for (const x of first) {
    const inSecond = second.has(x);
    if (!inSecond) only1.push(x);
  }
  for (const y of second) {
    const inFirst = first.has(y);
    if (!inFirst) only2.push(y);
  }
  return [only1, only2];
}
