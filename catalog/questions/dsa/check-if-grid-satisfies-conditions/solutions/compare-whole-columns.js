function satisfiesConditions(grid) {
  const m = grid.length, n = grid[0].length;
  for (let j = 0; j < n; j++) {
    for (let i = 0; i < m; i++) {
      const value = grid[i][j];
      for (let k = i + 1; k < m; k++) {
        if (value !== grid[k][j]) return false;
      }
      if (j + 1 < n && value === grid[i][j + 1]) return false;
    }
  }
  return true;
}
