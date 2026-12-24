function minDifficulty(jobDifficulty, d) {
  const n = jobDifficulty.length;
  if (n < d) return -1;
  const INF = Infinity;
  // best[i]: lowest total for the first i jobs over the days handled so far.
  let best = new Array(n + 1).fill(INF);
  best[0] = 0;
  for (let day = 1; day <= d; day++) {
    const fewer = best; // the same totals with one day fewer
    best = new Array(n + 1).fill(INF);
    for (let i = 1; i <= n; i++) {
      // The newest day does jobs p to i - 1. Walk p back, keeping the hardest job seen.
      let hardest = 0;
      for (let p = i - 1; p >= 0; p--) {
        hardest = Math.max(hardest, jobDifficulty[p]);
        const total = fewer[p] + hardest;
        best[i] = Math.min(best[i], total);
      }
    }
  }
  return best[n];
}
