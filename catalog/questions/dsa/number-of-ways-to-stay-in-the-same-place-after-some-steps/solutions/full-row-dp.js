function numWays(steps, arrLen) {
  const MOD = 1000000007;
  let ways = new Array(arrLen).fill(0);
  ways[0] = 1;
  for (let left = steps - 1; left >= 0; left--) { // the steps still to make after this one
    const before = ways;
    ways = new Array(arrLen).fill(0);
    for (let pos = 0; pos < arrLen; pos++) {
      const count = before[pos];
      if (count === 0) continue;
      ways[pos] = (ways[pos] + count) % MOD;
      if (pos > 0) ways[pos - 1] = (ways[pos - 1] + count) % MOD;
      if (pos + 1 < arrLen) ways[pos + 1] = (ways[pos + 1] + count) % MOD;
    }
  }
  const answer = ways[0];
  return answer;
}
