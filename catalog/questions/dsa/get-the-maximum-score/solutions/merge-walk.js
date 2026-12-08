function maxSum(nums1, nums2) {
  const MOD = 1000000007;
  let i = 0;
  let j = 0;
  let a = 0;
  let b = 0;
  while (i < nums1.length || j < nums2.length) {
    if (j >= nums2.length || (i < nums1.length && nums1[i] < nums2[j])) {
      a += nums1[i++];
    } else if (i >= nums1.length || nums2[j] < nums1[i]) {
      b += nums2[j++];
    } else {
      const best = Math.max(a, b) + nums1[i];
      a = best;
      b = best;
      i++;
      j++;
    }
  }
  return Math.max(a, b) % MOD;
}
