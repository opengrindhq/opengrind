function numRollsToTarget(n, k, target) {
  const MOD = 1000000007;
  let prev = new Array(target + 1).fill(0);
  prev[0] = 1;
  for (let d = 0; d < n; d++) {
    const prefix = new Array(target + 2).fill(0);
    for (let s = 0; s <= target; s++) {
      prefix[s + 1] = (prefix[s] + prev[s]) % MOD;
    }
    const cur = new Array(target + 1).fill(0);
    for (let s = 0; s <= target; s++) {
      const low = Math.max(0, s - k);
      cur[s] = ((prefix[s] - prefix[low]) % MOD + MOD) % MOD;
    }
    prev = cur;
  }
  return prev[target];
}
