function subarraysDivByK(nums, k) {
  const seen = new Array(k).fill(0); // seen[r]: how many running totals so far left remainder r
  seen[0] = 1; // the empty running total, before the first number
  let remainder = 0;
  let count = 0;
  for (const x of nums) {
    const carried = remainder + x;
    remainder = ((carried % k) + k) % k; // JavaScript keeps the sign, so fix it
    const found = seen[remainder];
    count += found;
    seen[remainder]++;
  }
  return count;
}
