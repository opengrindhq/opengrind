function minDifficulty(jobDifficulty, d) {
  const n = jobDifficulty.length;
  if (n < d) return -1;
  const INF = Infinity;

  // Lowest total for the jobs from start to the end, using exactly `days` days.
  function cheapest(start, days) {
    if (start === n || days === 0) return start === n && days === 0 ? 0 : INF;
    let best = INF;
    let hardest = 0;
    for (let end = start; end < n; end++) {
      // Today does jobs start to end. Later days do the rest.
      hardest = Math.max(hardest, jobDifficulty[end]);
      best = Math.min(best, hardest + cheapest(end + 1, days - 1));
    }
    return best;
  }

  return cheapest(0, d);
}
