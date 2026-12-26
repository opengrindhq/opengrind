function onesMinusZeros(grid) {
  const m = grid.length, n = grid[0].length;
  // First pass: count the ones in every row and every column, once.
  const rowOnes = new Array(m).fill(0);
  const colOnes = new Array(n).fill(0);
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      rowOnes[r] += grid[r][c];
      colOnes[c] += grid[r][c];
    }
  }
  // Second pass: a line's part is its ones minus its zeros. A row has n cells, a column has m.
  const diff = [];
  for (let r = 0; r < m; r++) {
    const row = [];
    const rowZeros = n - rowOnes[r];
    const rowPart = rowOnes[r] - rowZeros;
    for (let c = 0; c < n; c++) {
      const colZeros = m - colOnes[c];
      const colPart = colOnes[c] - colZeros;
      row.push(rowPart + colPart);
    }
    diff.push(row);
  }
  return diff;
}
