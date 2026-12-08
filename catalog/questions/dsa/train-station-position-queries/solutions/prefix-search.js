function stationAtMinutes(dwell, queries) {
  const n = dwell.length;
  const stations = [];
  const starts = [0];
  for (let i = 0; i < 2 * n; i++) {
    const idx = i < n ? i : 2 * n - 1 - i;
    stations.push(idx + 1);
    starts.push(starts[starts.length - 1] + dwell[idx]);
  }
  const loop = starts[starts.length - 1];
  return queries.map((q) => {
    const t = q % loop;
    let lo = 0, hi = 2 * n;
    while (lo < hi) {
      const mid = Math.floor((lo + hi + 1) / 2);
      if (starts[mid] <= t) lo = mid; else hi = mid - 1;
    }
    return stations[lo];
  });
}
