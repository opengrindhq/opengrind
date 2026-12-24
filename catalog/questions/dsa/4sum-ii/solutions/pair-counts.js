function fourSumCount(nums1, nums2, nums3, nums4) {
  // counts.get(s) is how many pairs of one number from nums1 and one from nums2 sum to s.
  const counts = new Map();
  for (const a of nums1) {
    for (const b of nums2) {
      const first = a + b;
      counts.set(first, (counts.get(first) || 0) + 1);
    }
  }
  let tuples = 0;
  for (const c of nums3) {
    for (const d of nums4) {
      const second = c + d;
      const need = -second;  // the only first sum that brings the total to zero
      const found = counts.get(need) || 0;
      tuples += found;
    }
  }
  return tuples;
}
