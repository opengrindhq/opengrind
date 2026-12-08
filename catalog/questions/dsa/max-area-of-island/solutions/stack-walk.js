function maxAreaOfIsland(grid) {
  const m = grid.length, n = grid[0].length;
  const seen = Array.from({ length: m }, () => new Array(n).fill(false));
  let best = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 0 || seen[r][c]) continue;
      seen[r][c] = true;
      const stack = [[r, c]];
      let area = 0;
      while (stack.length > 0) {
        const [y, x] = stack.pop();
        area++;
        for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
          if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] === 1 && !seen[ny][nx]) {
            seen[ny][nx] = true;
            stack.push([ny, nx]);
          }
        }
      }
      best = Math.max(best, area);
    }
  }
  return best;
}
