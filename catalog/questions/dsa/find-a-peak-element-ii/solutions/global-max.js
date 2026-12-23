function findPeakGrid(mat) {
  const m = mat.length;
  const n = mat[0].length;
  let bestRow = 0;
  let bestCol = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (mat[r][c] > mat[bestRow][bestCol]) {
        bestRow = r;
        bestCol = c;
      }
    }
  }
  return [bestRow, bestCol];
}
