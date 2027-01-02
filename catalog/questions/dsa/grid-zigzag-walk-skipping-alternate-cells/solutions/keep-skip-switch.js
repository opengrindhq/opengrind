function zigzagTraversal(grid) {
  const kept = [];
  let keep = true; // set once, before the first row: it carries on from row to row
  for (let r = 0; r < grid.length; r++) {
    const width = grid[r].length;
    for (let step = 0; step < width; step++) {
      const c = r % 2 === 0 ? step : width - 1 - step;
      const value = grid[r][c];
      if (keep) {
        kept.push(value);
      }
      keep = !keep;
    }
  }
  return kept;
}
