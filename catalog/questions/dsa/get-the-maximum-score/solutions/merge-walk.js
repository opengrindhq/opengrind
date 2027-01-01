function maxSum(nums1, nums2) {
  const MOD = 1000000007;
  let i = 0;
  let j = 0;
  let a = 0; // the best total of a path now on nums1
  let b = 0; // and on nums2
  while (i < nums1.length || j < nums2.length) {
    if (j >= nums2.length || (i < nums1.length && nums1[i] < nums2[j])) {
      const value = nums1[i];
      a += value;
      i++;
    } else if (i >= nums1.length || nums2[j] < nums1[i]) {
      const value = nums2[j];
      b += value;
      j++;
    } else {
      const value = nums1[i];
      const kept = Math.max(a, b); // either list can be reached from here, so only the larger total matters
      a = kept + value;
      b = kept + value;
      i++;
      j++;
    }
  }
  return Math.max(a, b) % MOD;
}
