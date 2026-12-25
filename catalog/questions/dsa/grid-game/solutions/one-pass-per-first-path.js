function gridGame(grid) {
  const n = grid[0].length;
  let best = Infinity;
  for (let j = 0; j < n; j++) {
    const top = grid[0].map((v, c) => (c <= j ? 0 : v));
    const bottom = grid[1].map((v, c) => (c >= j ? 0 : v));
    // One sweep finds the second robot's best turning column for this first path.
    let prefix = 0;
    let suffix = bottom.reduce((sum, v) => sum + v, 0);
    let second = 0;
    for (let k = 0; k < n; k++) {
      prefix += top[k];
      const total = prefix + suffix;
      second = Math.max(second, total);
      suffix -= bottom[k];
    }
    best = Math.min(best, second);
  }
  return best;
}
