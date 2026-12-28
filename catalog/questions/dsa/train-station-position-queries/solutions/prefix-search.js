function stationAtMinutes(dwell, queries) {
  const n = dwell.length;
  const stations = []; // the stops of one loop: out, then back
  const starts = [0]; // starts[i] is the minute stop i begins
  for (let i = 0; i < 2 * n; i++) {
    const station = i < n ? i + 1 : 2 * n - i;
    const start = starts[starts.length - 1];
    const wait = dwell[station - 1];
    stations.push(station);
    starts.push(start + wait); // the next stop begins when this one ends
  }
  const loop = starts[starts.length - 1];

  const answers = [];
  for (const q of queries) {
    const t = q % loop; // the minute within its loop
    // Stop lo begins at or before minute t. Every stop after hi begins later than t.
    let lo = 0, hi = 2 * n;
    while (lo < hi) {
      const mid = Math.floor((lo + hi + 1) / 2);
      if (starts[mid] <= t) lo = mid;
      else hi = mid - 1;
    }
    answers.push(stations[lo]);
  }
  return answers;
}
