function minNumber(nums1, nums2) {
  const inFirst = new Set(nums1);
  const inSecond = new Set(nums2);
  for (let digit = 1; digit <= 9; digit++) {
    if (inFirst.has(digit) && inSecond.has(digit)) return digit; // one digit beats any two-digit number
  }
  const smallest1 = Math.min(...nums1);
  const smallest2 = Math.min(...nums2);
  const tens = Math.min(smallest1, smallest2);
  const ones = Math.max(smallest1, smallest2);
  return tens * 10 + ones;
}
