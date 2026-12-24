function findMinDifference(timePoints) {
  const minutes = timePoints.map((t) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3)));
  minutes.sort((a, b) => a - b);
  // The gap across midnight, from the last time of the day back to the first.
  const wrap = minutes[0] + 1440 - minutes[minutes.length - 1];
  let best = wrap;
  for (let i = 1; i < minutes.length; i++) {
    const previous = minutes[i - 1];
    const current = minutes[i];
    const gap = current - previous;
    best = Math.min(best, gap);
  }
  return best;
}
