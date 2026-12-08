function minOperations(nums1, nums2, k) {
  if (k === 0) return nums1.every((v, i) => v === nums2[i]) ? 0 : -1;
  let positive = 0, net = 0;
  for (let i = 0; i < nums1.length; i++) {
    const d = nums1[i] - nums2[i];
    if (d % k !== 0) return -1;
    net += d;
    if (d > 0) positive += d;
  }
  return net !== 0 ? -1 : positive / k;
}
