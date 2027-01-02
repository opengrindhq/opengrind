function minFlips(grid) {
  const m = grid.length, n = grid[0].length;
  const INF = Infinity;
  // Each group is the cells tied together by the row and column mirrors. Visit one cell per group.
  const groups = [];
  for (let i = 0; i < Math.floor((m + 1) / 2); i++) {
    const mirrorRow = m - 1 - i;
    const rows = mirrorRow === i ? [i] : [i, mirrorRow];
    for (let j = 0; j < Math.floor((n + 1) / 2); j++) {
      const mirrorCol = n - 1 - j;
      const cols = mirrorCol === j ? [j] : [j, mirrorCol];
      const size = rows.length * cols.length;
      let ones = 0;
      for (const r of rows) {
        for (const c of cols) {
          ones += grid[r][c];
        }
      }
      const zeros = size - ones;
      groups.push([size, ones, zeros]);
    }
  }

  // Fewest flips for group g and the groups after it, when the groups before it hold `total` 1s.
  function fewest(g, total) {
    if (g === groups.length) {
      return total % 4 === 0 ? 0 : INF;
    }
    const [size, ones, zeros] = groups[g];
    let best = INF;
    for (let value = 0; value < 2; value++) {
      // Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
      const cost = value === 0 ? ones : zeros;
      const withGroup = total + size * value;
      const after = fewest(g + 1, withGroup);
      const flips = cost + after;
      best = Math.min(best, flips);
    }
    return best;
  }

  return fewest(0, 0);
}
