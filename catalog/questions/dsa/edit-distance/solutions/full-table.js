function minDistance(word1, word2) {
  const n = word1.length;
  const m = word2.length;
  // dp[i][j]: the fewest changes that turn the first i letters of word1 into the first j of word2.
  const dp = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
  for (let i = 0; i <= n; i++) dp[i][0] = i;
  for (let j = 0; j <= m; j++) dp[0][j] = j;
  for (let i = 1; i <= n; i++) {
    const a = word1[i - 1];
    for (let j = 1; j <= m; j++) {
      const b = word2[j - 1];
      const above = dp[i - 1][j];
      const left = dp[i][j - 1];
      const corner = dp[i - 1][j - 1];
      if (a === b) {
        dp[i][j] = corner;
      } else {
        // One change: remove a (above), add b (left) or swap a for b (corner).
        dp[i][j] = 1 + Math.min(above, left, corner);
      }
    }
  }
  return dp[n][m];
}
