function maxMinDistance(side, points, k) {
  const n = points.length;
  const dist = points.map(a => points.map(b => Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1])));
  let best = 0;
  const chosen = [];
  function search(start, current) {
    const size = chosen.length;
    if (size === k) {
      best = Math.max(best, current);
      return;
    }
    for (let i = start; i < n; i++) {
      if (n - i < k - size) break; // too few points left to fill the set
      let closest = Infinity;
      for (const j of chosen) closest = Math.min(closest, dist[i][j]);
      const score = Math.min(current, closest);
      if (score <= best) continue; // more points can't raise this score
      chosen.push(i);
      search(i + 1, score);
      chosen.pop();
    }
  }
  search(0, Infinity);
  return best;
}
