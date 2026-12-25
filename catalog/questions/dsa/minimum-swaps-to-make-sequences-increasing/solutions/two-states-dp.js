function minSwap(nums1, nums2) {
  const n = nums1.length;
  let kept = 0;
  let swapped = 1;

  for (let i = 1; i < n; i++) {
    const straight = nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i];
    const crossed = nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i];
    let newKept = Infinity;
    let newSwapped = Infinity;

    if (straight) {
      newKept = Math.min(newKept, kept);
      newSwapped = Math.min(newSwapped, swapped + 1);
    }

    if (crossed) {
      newKept = Math.min(newKept, swapped);
      newSwapped = Math.min(newSwapped, kept + 1);
    }

    kept = newKept;
    swapped = newSwapped;
  }

  return Math.min(kept, swapped);
}
