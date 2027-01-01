function satisfiesConditions(grid) {
  const m = grid.length, n = grid[0].length;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      const value = grid[i][j];
      if (i + 1 < m) {
        const below = grid[i + 1][j];
        if (value !== below) return false;
      }
      if (j + 1 < n) {
        const right = grid[i][j + 1];
        if (value === right) return false;
      }
    }
  }
  return true;
}
