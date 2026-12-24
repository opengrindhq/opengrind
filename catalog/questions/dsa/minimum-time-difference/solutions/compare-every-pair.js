function findMinDifference(timePoints) {
  const minutes = timePoints.map((t) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3)));
  let best = 1440;
  for (let i = 0; i < minutes.length; i++) {
    for (let j = i + 1; j < minutes.length; j++) {
      const direct = Math.abs(minutes[i] - minutes[j]);
      // The other way round the clock crosses midnight.
      const around = 1440 - direct;
      const gap = Math.min(direct, around);
      best = Math.min(best, gap);
    }
  }
  return best;
}
