function maxMinDistance(side, points, k) {
  const n = points.length;
  const dist = points.map(a => points.map(b => Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1])));
  let best = 0;
  const chosen = [];
  function search(start, current) {
    if (chosen.length === k) {
      best = Math.max(best, current);
      return;
    }
    for (let i = start; i < n; i++) {
      if (n - i < k - chosen.length) break;
      let next = current;
      for (const j of chosen) next = Math.min(next, dist[i][j]);
      if (next <= best) continue;
      chosen.push(i);
      search(i + 1, next);
      chosen.pop();
    }
  }
  search(0, Infinity);
  return best;
}
