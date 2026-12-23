function isSubsequence(s, t) {
  const n = s.length, m = t.length;
  // lcs[i][j]: the most letters shared, in order, by the first i letters of s and the first j of t.
  const lcs = Array.from({ length: n + 1 }, () => new Array(m + 1).fill(0));
  for (let i = 1; i <= n; i++) {
    const a = s[i - 1];
    for (let j = 1; j <= m; j++) {
      const b = t[j - 1];
      const diag = lcs[i - 1][j - 1], up = lcs[i - 1][j], left = lcs[i][j - 1];
      let most;
      if (a === b) {
        most = diag + 1;
      } else {
        most = Math.max(up, left);
      }
      lcs[i][j] = most;
    }
  }
  return lcs[n][m] === n;
}
