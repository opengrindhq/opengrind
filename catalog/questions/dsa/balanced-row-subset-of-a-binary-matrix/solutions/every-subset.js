function balancedRowSubset(grid) {
  const m = grid.length;
  const n = grid[0].length;
  for (let subset = 1; subset < 2 ** m; subset++) {
    const rows = [];
    for (let i = 0; i < m; i++) if (Math.floor(subset / 2 ** i) % 2 === 1) rows.push(i);
    const limit = Math.floor(rows.length / 2);
    const sums = new Array(n).fill(0);
    for (const i of rows) for (let j = 0; j < n; j++) sums[j] += grid[i][j];
    const most = Math.max(...sums);
    if (most <= limit) return rows;
  }
  return [];
}
