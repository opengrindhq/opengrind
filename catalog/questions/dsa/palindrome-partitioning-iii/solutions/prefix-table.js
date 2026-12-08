function palindromePartition(s, k) {
  const n = s.length;
  const changes = Array.from({ length: n }, () => new Array(n).fill(0));
  for (let length = 2; length <= n; length++) {
    for (let i = 0; i + length - 1 < n; i++) {
      const j = i + length - 1;
      const inner = length > 2 ? changes[i + 1][j - 1] : 0;
      changes[i][j] = inner + (s[i] !== s[j] ? 1 : 0);
    }
  }
  const INF = 1000000;
  let best = new Array(n + 1).fill(INF);
  for (let i = 1; i <= n; i++) best[i] = changes[0][i - 1];
  for (let pieces = 2; pieces <= k; pieces++) {
    const next = new Array(n + 1).fill(INF);
    for (let i = pieces; i <= n; i++) {
      for (let t = pieces - 1; t < i; t++) {
        next[i] = Math.min(next[i], best[t] + changes[t][i - 1]);
      }
    }
    best = next;
  }
  return best[n];
}
