function maxDistToClosest(seats) {
  const people = [];
  for (let i = 0; i < seats.length; i++) {
    if (seats[i] === 1) people.push(i);
  }
  // Each end run has one person nearby, so its best seat is the one at the end of the row.
  const before = people[0];
  const after = seats.length - 1 - people[people.length - 1];
  let best = Math.max(before, after);
  // Between two neighbouring people, the best seat is halfway.
  for (let k = 1; k < people.length; k++) {
    const previous = people[k - 1], current = people[k];
    const gap = current - previous;
    const half = Math.floor(gap / 2);
    best = Math.max(best, half);
  }
  return best;
}
