function countDiPermutations(s) {
  const MOD = 1000000007;
  // ways[j]: arrangements of the numbers placed so far whose last number has rank j among them.
  let ways = [1];
  for (const letter of s) {
    const m = ways.length;
    // prefix[j]: the sum of the first j counts, so the ranks below j.
    const prefix = new Array(m + 1).fill(0);
    for (let k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
    const whole = prefix[m];
    const next = new Array(m + 1);
    for (let j = 0; j <= m; j++) {
      // A rise needs the ranks below j; a fall needs j or higher.
      next[j] = letter === 'I' ? prefix[j] : (whole - prefix[j] + MOD) % MOD;
    }
    ways = next;
  }
  return ways.reduce((a, w) => (a + w) % MOD, 0);
}
