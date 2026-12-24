function maxDistToClosest(seats) {
  const n = seats.length;
  let best = 0;
  for (let i = 0; i < n; i++) {
    if (seats[i] === 1) continue;
    let person = -1; // the nearest person found so far
    for (let j = 0; j < n; j++) {
      if (seats[j] === 1 && (person === -1 || Math.abs(i - j) < Math.abs(i - person))) {
        person = j;
      }
    }
    const nearest = Math.abs(i - person);
    best = Math.max(best, nearest);
  }
  return best;
}
