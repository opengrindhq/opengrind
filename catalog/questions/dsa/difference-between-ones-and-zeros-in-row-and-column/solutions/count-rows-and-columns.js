function onesMinusZeros(grid) {
  const m = grid.length, n = grid[0].length;
  const rowOnes = new Array(m).fill(0);
  const colOnes = new Array(n).fill(0);
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      rowOnes[r] += grid[r][c];
      colOnes[c] += grid[r][c];
    }
  }
  const diff = [];
  for (let r = 0; r < m; r++) {
    const row = [];
    for (let c = 0; c < n; c++) {
      row.push(rowOnes[r] + colOnes[c] - (n - rowOnes[r]) - (m - colOnes[c]));
    }
    diff.push(row);
  }
  return diff;
}
