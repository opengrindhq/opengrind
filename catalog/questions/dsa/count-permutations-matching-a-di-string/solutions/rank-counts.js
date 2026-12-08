function countDiPermutations(s) {
  const MOD = 1000000007;
  let ways = [1];
  for (const c of s) {
    const m = ways.length;
    const prefix = new Array(m + 1).fill(0);
    for (let k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
    const next = new Array(m + 1);
    for (let j = 0; j <= m; j++) {
      next[j] = c === 'I' ? prefix[j] : (prefix[m] - prefix[j] + MOD) % MOD;
    }
    ways = next;
  }
  return ways.reduce((a, w) => (a + w) % MOD, 0);
}
