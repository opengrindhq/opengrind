function maxEnemyKills(grid) {
  const m = grid.length, n = grid[0].length;
  let best = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] !== '0') continue;
      let kills = 0;
      let left = c, right = c;
      while (left > 0 && grid[r][left - 1] !== 'W') {
        left--;
        if (grid[r][left] === 'E') kills++;
      }
      while (right < n - 1 && grid[r][right + 1] !== 'W') {
        right++;
        if (grid[r][right] === 'E') kills++;
      }
      let top = r, bottom = r;
      while (top > 0 && grid[top - 1][c] !== 'W') {
        top--;
        if (grid[top][c] === 'E') kills++;
      }
      while (bottom < m - 1 && grid[bottom + 1][c] !== 'W') {
        bottom++;
        if (grid[bottom][c] === 'E') kills++;
      }
      best = Math.max(best, kills);
    }
  }
  return best;
}
