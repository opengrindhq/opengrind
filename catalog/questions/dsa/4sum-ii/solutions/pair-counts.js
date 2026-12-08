function fourSumCount(nums1, nums2, nums3, nums4) {
  const counts = new Map();
  for (const a of nums1) {
    for (const b of nums2) {
      const s = a + b;
      counts.set(s, (counts.get(s) || 0) + 1);
    }
  }
  let total = 0;
  for (const c of nums3) {
    for (const d of nums4) {
      total += counts.get(-(c + d)) || 0;
    }
  }
  return total;
}
