function minSkips(dist, speed, hoursBefore) {
  const n = dist.length;
  // The clock is kept in units of 1/speed hour, so every reading is a whole number.
  const limit = hoursBefore * speed;
  const unreachable = 1e9;

  // Fewest rests to skip from road i onwards, when the clock shows `clock` as road i starts.
  function fewest(i, clock) {
    const arrive = clock + dist[i];
    if (i === n - 1) return arrive <= limit ? 0 : unreachable;
    let best = unreachable;
    for (let skip = 0; skip < 2; skip++) {
      // Rest until the next whole hour, or skip the rest and leave straight away.
      const leave = skip === 1 ? arrive : Math.ceil(arrive / speed) * speed;
      best = Math.min(best, skip + fewest(i + 1, leave));
    }
    return best;
  }

  const result = fewest(0, 0);
  return result >= unreachable ? -1 : result;
}
