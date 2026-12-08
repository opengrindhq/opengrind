function minSwap(nums1, nums2) {
  const n = nums1.length;
  let noSwap = 0;
  let swap = 1;

  for (let i = 1; i < n; i++) {
    let newNoSwap = Infinity;
    let newSwap = Infinity;

    if (nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i]) {
      newNoSwap = Math.min(newNoSwap, noSwap);
      newSwap = Math.min(newSwap, swap + 1);
    }

    if (nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i]) {
      newNoSwap = Math.min(newNoSwap, swap);
      newSwap = Math.min(newSwap, noSwap + 1);
    }

    noSwap = newNoSwap;
    swap = newSwap;
  }

  return Math.min(noSwap, swap);
}
