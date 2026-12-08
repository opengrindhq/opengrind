function maxDeleteOperations(s) {
  const n = s.length;
  const dp = new Array(n + 1).fill(0);
  let prev = new Array(n + 1).fill(0);
  for (let i = n - 1; i >= 0; i--) {
    const cur = new Array(n + 1).fill(0);
    for (let j = i + 1; j < n; j++) {
      if (s[j] === s[i]) cur[j] = prev[j + 1] + 1;
    }
    let best = 0;
    for (let len = 1; len <= Math.floor((n - i) / 2); len++) {
      if (cur[i + len] >= len) best = Math.max(best, dp[i + len]);
    }
    dp[i] = best + 1;
    prev = cur;
  }
  return dp[0];
}
