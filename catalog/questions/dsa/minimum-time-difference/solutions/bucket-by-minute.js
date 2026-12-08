function findMinDifference(timePoints) {
  const seen = new Array(1440).fill(false);
  for (const t of timePoints) {
    const minute = Number(t.slice(0, 2)) * 60 + Number(t.slice(3));
    if (seen[minute]) return 0;
    seen[minute] = true;
  }
  let first = -1;
  let previous = -1;
  let best = 1440;
  for (let m = 0; m < 1440; m++) {
    if (!seen[m]) continue;
    if (first < 0) {
      first = m;
    } else {
      best = Math.min(best, m - previous);
    }
    previous = m;
  }
  return Math.min(best, first + 1440 - previous);
}
