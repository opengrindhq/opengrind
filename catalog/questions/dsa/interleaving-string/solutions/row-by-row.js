function isInterleave(s1, s2, s3) {
  const m = s1.length, n = s2.length;
  if (m + n !== s3.length) return false;
  // dp[j]: can the first i letters of s1 and the first j letters of s2 make the first i + j letters of s3?
  const dp = new Array(n + 1).fill(false);
  dp[0] = true;
  for (let j = 1; j <= n; j++) {
    const letter = s3[j - 1], s2Letter = s2[j - 1];
    dp[j] = dp[j - 1] && s2Letter === letter;
  }
  for (let i = 1; i <= m; i++) {
    let letter = s3[i - 1];
    const s1Letter = s1[i - 1];
    dp[0] = dp[0] && s1Letter === letter;
    for (let j = 1; j <= n; j++) {
      letter = s3[i + j - 1];
      const s2Letter = s2[j - 1];
      const above = dp[j], left = dp[j - 1]; // dp[j] still holds the row above, dp[j - 1] already this row
      const fromS1 = above && s1Letter === letter;
      const fromS2 = left && s2Letter === letter;
      dp[j] = fromS1 || fromS2;
    }
  }
  return dp[n];
}
