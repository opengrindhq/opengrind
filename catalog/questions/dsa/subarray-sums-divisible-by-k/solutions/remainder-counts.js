function subarraysDivByK(nums, k) {
  const counts = new Array(k).fill(0);
  counts[0] = 1; // the empty running total, before the first number
  let remainder = 0;
  let total = 0;
  for (const x of nums) {
    remainder = (((remainder + x) % k) + k) % k; // JavaScript keeps the sign, so fix it
    total += counts[remainder];
    counts[remainder]++;
  }
  return total;
}
