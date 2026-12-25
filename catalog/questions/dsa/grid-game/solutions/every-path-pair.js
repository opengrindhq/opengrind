function gridGame(grid) {
  const n = grid[0].length;
  let best = Infinity;
  for (let j = 0; j < n; j++) {
    // The first robot turns down at column j; zero every cell it walks on.
    const top = grid[0].map((v, c) => (c <= j ? 0 : v));
    const bottom = grid[1].map((v, c) => (c >= j ? 0 : v));
    // Try every turning column for the second robot, adding up its route from scratch.
    let second = 0;
    for (let k = 0; k < n; k++) {
      let total = 0;
      for (let c = 0; c <= k; c++) total += top[c];
      for (let c = k; c < n; c++) total += bottom[c];
      second = Math.max(second, total);
    }
    best = Math.min(best, second);
  }
  return best;
}
