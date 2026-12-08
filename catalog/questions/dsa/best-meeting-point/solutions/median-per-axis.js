function minTotalDistance(grid) {
  const m = grid.length;
  const n = grid[0].length;
  const rows = [];
  const cols = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) rows.push(r);
    }
  }
  for (let c = 0; c < n; c++) {
    for (let r = 0; r < m; r++) {
      if (grid[r][c] === 1) cols.push(c);
    }
  }
  return spread(rows) + spread(cols);
}

function spread(values) {
  const median = values[Math.floor(values.length / 2)];
  let total = 0;
  for (const v of values) total += Math.abs(v - median);
  return total;
}
