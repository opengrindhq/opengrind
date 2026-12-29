function numMovesStones(a, b, c) {
  const [x, y, z] = [a, b, c].sort((p, q) => p - q);

  // Most moves: an outer stone steps in by one spot at a time.
  let low = x;
  let high = z;
  let most = 0;
  let free = high - low - 2;
  while (free > 0) {
    if (high - y > 1) {
      high -= 1;
    } else {
      low += 1;
    }
    free = high - low - 2;
    most += 1;
  }

  // Fewest moves: try every first move. If none ends the game, two moves always can.
  let least = z - x === 2 ? 0 : 2;
  for (const lifted of [x, z]) {
    for (let lands = x + 1; lands < z; lands++) {
      if (lands === y) continue;
      const left = lifted === x ? y : x;
      const right = lifted === z ? y : z;
      const first = Math.min(left, lands);
      const last = Math.max(right, lands);
      const apart = last - first;
      if (apart === 2) least = 1;
    }
  }
  return [least, most];
}
