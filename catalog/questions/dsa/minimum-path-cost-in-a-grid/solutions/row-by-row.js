function minPathCost(grid, moveCost) {
  const m = grid.length;
  const n = grid[0].length;
  let cost = grid[0].slice();
  for (let r = 1; r < m; r++) {
    const next = [];
    for (let j = 0; j < n; j++) {
      let best = Infinity;
      for (let i = 0; i < n; i++) {
        best = Math.min(best, cost[i] + moveCost[grid[r - 1][i]][j]);
      }
      next.push(best + grid[r][j]);
    }
    cost = next;
  }
  return Math.min(...cost);
}
