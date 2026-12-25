function onesMinusZeros(grid) {
  const m = grid.length, n = grid[0].length;
  const diff = [];
  for (let r = 0; r < m; r++) {
    const row = [];
    for (let c = 0; c < n; c++) {
      // Every cell counts its whole row and its whole column again.
      let rowOnes = 0, colOnes = 0;
      for (let k = 0; k < n; k++) rowOnes += grid[r][k];
      for (let k = 0; k < m; k++) colOnes += grid[k][c];
      const rowPart = rowOnes - (n - rowOnes);
      const colPart = colOnes - (m - colOnes);
      row.push(rowPart + colPart);
    }
    diff.push(row);
  }
  return diff;
}
