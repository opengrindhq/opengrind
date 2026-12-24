function numRollsToTarget(n, k, target) {
  const MOD = 1000000007;
  // table[d][s] is the number of ways d dice can show a total of s.
  const table = Array.from({ length: n + 1 }, () => new Array(target + 1).fill(0));
  table[0][0] = 1;
  for (let d = 1; d <= n; d++) {
    const before = table[d - 1];
    for (let s = 0; s <= target; s++) {
      // The last die shows a face from 1 to top: no more than k, and no more than the total itself.
      const top = Math.min(k, s);
      let total = 0;
      for (let face = 1; face <= top; face++) {
        total += before[s - face];
      }
      table[d][s] = total % MOD;
    }
  }
  return table[n][target];
}
