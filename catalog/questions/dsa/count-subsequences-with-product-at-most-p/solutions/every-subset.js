function countProductSubsequences(nums, p) {
  const MOD = 1000000007;
  const n = nums.length;
  let count = 0;
  for (let mask = 1; mask < 2 ** n; mask++) {
    // Each bit of mask says whether that position is taken. Starting at 1 leaves out the empty choice.
    const chosen = [];
    let product = 1;
    for (let i = 0; i < n; i++) {
      if (Math.floor(mask / 2 ** i) % 2 === 1) {
        chosen.push(i);
        // Past p the exact product doesn't matter, so hold it at p + 1.
        product = Math.min(product * nums[i], p + 1);
      }
    }
    if (product <= p) count++;
  }
  return count % MOD;
}
