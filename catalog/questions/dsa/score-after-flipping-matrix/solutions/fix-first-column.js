function matrixScore(grid) {
  const m = grid.length, n = grid[0].length;
  const flip = grid.map((row) => (row[0] === 0 ? 1 : 0));
  let total = 0;
  for (let j = 0; j < n; j++) {
    let ones = 0;
    for (let i = 0; i < m; i++) ones += grid[i][j] ^ flip[i];
    ones = Math.max(ones, m - ones);
    total += ones * 2 ** (n - 1 - j);
  }
  return total;
}
