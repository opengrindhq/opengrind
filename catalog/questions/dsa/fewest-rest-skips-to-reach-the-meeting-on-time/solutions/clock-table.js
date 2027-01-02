function minSkips(dist, speed, hoursBefore) {
  const n = dist.length;
  // The clock is kept in units of 1/speed hour, so every reading is a whole number.
  const unreachable = Infinity;
  const limit = hoursBefore * speed;
  let best = new Array(n + 1).fill(unreachable);
  best[0] = 0;
  for (let i = 0; i < n; i++) {
    const isLast = i === n - 1;
    const before = best;
    best = new Array(n + 1).fill(unreachable);
    for (let j = 0; j <= i; j++) {
      if (before[j] === unreachable) continue;
      const arrive = before[j] + dist[i];
      const rested = isLast ? arrive : Math.ceil(arrive / speed) * speed;
      best[j] = Math.min(best[j], rested);
      best[j + 1] = Math.min(best[j + 1], arrive);
    }
  }
  for (let skips = 0; skips <= n; skips++) {
    if (best[skips] <= limit) return skips;
  }
  return -1;
}
