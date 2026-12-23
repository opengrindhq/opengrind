/**
 * @param {string} s
 * @return {number}
 */
function longestPalindromeSubseq(s) {
  const n = s.length;
  // dp[i][j]: the longest palindrome in the piece from s[i] to s[j]. An empty piece, j before i, stays 0.
  const dp = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let i = n - 1; i >= 0; i--) {
    const first = s[i];
    dp[i][i] = 1;
    for (let j = i + 1; j < n; j++) {
      const last = s[j];
      const inside = dp[i + 1][j - 1], below = dp[i + 1][j], left = dp[i][j - 1];
      if (first === last) {
        // Keep both ends around the best of the piece inside them.
        dp[i][j] = inside + 2;
      } else {
        // Both ends can't stay: drop the first (below) or the last (left).
        dp[i][j] = Math.max(below, left);
      }
    }
  }
  return dp[0][n - 1];
}
