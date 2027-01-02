function subsequencePairCount(nums) {
  const MOD = 1000000007;
  const n = nums.length;
  const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
  let total = 0;
  // Each position is left out (0), goes to the first side (1) or goes to the second side (2).
  const choice = new Array(n).fill(0);
  while (true) {
    let first = 0; // the GCD of each side, 0 while the side is empty
    let second = 0;
    for (let i = 0; i < n; i++) {
      if (choice[i] === 1) first = gcd(first, nums[i]);
      if (choice[i] === 2) second = gcd(second, nums[i]);
    }
    if (first === second && first > 0) total = (total + 1) % MOD;
    // Move to the next split, as a counter does: the last position changes fastest.
    let i = n - 1;
    while (i >= 0 && choice[i] === 2) choice[i--] = 0;
    if (i < 0) return total;
    choice[i]++;
  }
}
