function maxDistToClosest(seats) {
  const n = seats.length;
  let first = -1;
  let last = -1;
  let best = 0;
  for (let i = 0; i < n; i++) {
    if (seats[i] === 1) {
      if (first < 0) {
        first = i;
      } else {
        best = Math.max(best, Math.floor((i - last) / 2));
      }
      last = i;
    }
  }
  return Math.max(best, first, n - 1 - last);
}
