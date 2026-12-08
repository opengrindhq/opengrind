function minDifficulty(jobDifficulty, d) {
  const n = jobDifficulty.length;
  if (n < d) return -1;
  const INF = Infinity;
  // best[i]: lowest total for the first i jobs over the days handled so far.
  let best = new Array(n + 1).fill(INF);
  best[0] = 0;
  for (let day = 0; day < d; day++) {
    const next = new Array(n + 1).fill(INF);
    for (let i = 1; i <= n; i++) {
      let hardest = 0;
      for (let j = i - 1; j >= 0; j--) {
        hardest = Math.max(hardest, jobDifficulty[j]);
        next[i] = Math.min(next[i], best[j] + hardest);
      }
    }
    best = next;
  }
  return best[n];
}
