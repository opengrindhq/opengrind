function fourSumCount(nums1, nums2, nums3, nums4) {
  let tuples = 0;
  for (const a of nums1) {
    for (const b of nums2) {
      for (const c of nums3) {
        for (const d of nums4) {
          if (a + b + c + d === 0) {
            tuples++;
          }
        }
      }
    }
  }
  return tuples;
}
