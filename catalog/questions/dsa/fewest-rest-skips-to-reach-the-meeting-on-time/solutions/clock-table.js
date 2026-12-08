function minSkips(dist, speed, hoursBefore) {
  const n = dist.length;
  // The clock is kept in units of 1/speed hour, so every reading is a whole number.
  const unreachable = Infinity;
  const limit = hoursBefore * speed;
  let best = new Array(n + 1).fill(unreachable);
  best[0] = 0;
  for (let i = 0; i < n; i++) {
    const isLast = i === n - 1;
    const upcoming = new Array(n + 1).fill(unreachable);
    for (let j = 0; j <= i; j++) {
      if (best[j] === unreachable) continue;
      const arrive = best[j] + dist[i];
      const rested = isLast ? arrive : Math.ceil(arrive / speed) * speed;
      upcoming[j] = Math.min(upcoming[j], rested);
      upcoming[j + 1] = Math.min(upcoming[j + 1], arrive);
    }
    best = upcoming;
  }
  for (let j = 0; j <= n; j++) {
    if (best[j] <= limit) return j;
  }
  return -1;
}
