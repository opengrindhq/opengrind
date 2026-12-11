function largestNewIsland(grid) {
  const rows = grid.length, cols = grid[0].length;
  const free = grid.map((row) => row.map((v) => v === 0));
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] !== 1) continue;
      for (let y = Math.max(0, r - 1); y < Math.min(rows, r + 2); y++) {
        for (let x = Math.max(0, c - 1); x < Math.min(cols, c + 2); x++) free[y][x] = false;
      }
    }
  }
  let best = 0;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (!free[r][c]) continue;
      free[r][c] = false;
      const stack = [[r, c]];
      let size = 0;
      while (stack.length > 0) {
        const [y, x] = stack.pop();
        size++;
        for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
          if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && free[ny][nx]) {
            free[ny][nx] = false;
            stack.push([ny, nx]);
          }
        }
      }
      best = Math.max(best, size);
    }
  }
  return best;
}
