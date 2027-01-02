function minNumber(nums1, nums2) {
  let best = 100; // larger than any two-digit number
  for (const digit1 of nums1) {
    for (const digit2 of nums2) {
      let number;
      if (digit1 === digit2) {
        number = digit1;
      } else {
        number = Math.min(digit1, digit2) * 10 + Math.max(digit1, digit2);
      }
      best = Math.min(best, number);
    }
  }
  return best;
}
