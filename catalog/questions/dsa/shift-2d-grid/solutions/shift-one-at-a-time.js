function shiftGrid(grid, k) {
  const m = grid.length, n = grid[0].length;
  for (let shift = 1; shift <= k; shift++) {
    const last = grid[m - 1][n - 1];
    const moved = [];
    for (let i = 0; i < m; i++) {
      const row = [];
      for (let j = 0; j < n; j++) {
        if (j > 0) row.push(grid[i][j - 1]);
        else if (i > 0) row.push(grid[i - 1][n - 1]);
        else row.push(last);
      }
      moved.push(row);
    }
    grid = moved;
  }
  return grid;
}
