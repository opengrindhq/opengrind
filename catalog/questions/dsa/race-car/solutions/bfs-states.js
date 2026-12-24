function racecar(target) {
  // Some shortest program stays within this limit, so the search can too, and it ends.
  const limit = 2 * target + 1;
  const width = 2 * limit + 1;
  const key = (p, s) => (p + limit) * width + (s + limit);
  const fewest = new Map([[key(0, 1), 0]]); // (position, speed) -> instructions in the shortest program
  const queue = [[0, 1, 0]];
  for (let head = 0; head < queue.length; head++) {
    const [pos, speed, steps] = queue[head];
    if (pos === target) return steps;
    const moves = [
      [pos + speed, speed * 2], // A
      [pos, speed > 0 ? -1 : 1], // R
    ];
    const after = steps + 1;
    for (const [p, s] of moves) {
      if (Math.abs(p) <= limit && Math.abs(s) <= limit && !fewest.has(key(p, s))) {
        fewest.set(key(p, s), after);
        queue.push([p, s, after]);
      }
    }
  }
  return -1;
}
