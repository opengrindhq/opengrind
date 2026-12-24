function numRollsToTarget(n, k, target) {
  const MOD = 1000000007;
  // cur[s] is the number of ways the dice so far can show a total of s. With no dice, only 0 is possible.
  let cur = new Array(target + 1).fill(0);
  cur[0] = 1;
  for (let d = 1; d <= n; d++) {
    const prev = cur;
    // prefix[i] is the sum of the first i entries of prev.
    const prefix = new Array(target + 2).fill(0);
    for (let s = 0; s <= target; s++) {
      prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
    }
    cur = new Array(target + 1).fill(0);
    for (let s = 0; s <= target; s++) {
      // The last die shows 1 to k, so the dice before it made a total from low to s - 1.
      const low = Math.max(0, s - k);
      cur[s] = (prefix[s] - prefix[low] + MOD) % MOD;
    }
  }
  return cur[target];
}
