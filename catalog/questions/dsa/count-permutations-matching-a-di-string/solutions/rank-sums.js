function countDiPermutations(s) {
  const MOD = 1000000007;
  const n = s.length;
  // ways[i][j]: arrangements that fit the first i letters and whose last number has rank j.
  const ways = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
  ways[0][0] = 1;
  for (let i = 0; i < n; i++) {
    const letter = s[i];
    for (let j = 0; j <= i + 1; j++) {
      // The ranks the last number could have had before rank j was put after it.
      const low = letter === 'I' ? 0 : j;
      const high = letter === 'I' ? j - 1 : i;
      let total = 0;
      for (let k = low; k <= high; k++) total += ways[i][k];
      ways[i + 1][j] = total % MOD;
    }
  }
  let answer = 0;
  for (const w of ways[n]) answer = (answer + w) % MOD;
  return answer;
}
