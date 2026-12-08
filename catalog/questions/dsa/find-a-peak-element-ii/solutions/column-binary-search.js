function findPeakGrid(mat) {
  const m = mat.length;
  const n = mat[0].length;
  let low = 0;
  let high = n - 1;
  while (low <= high) {
    const mid = Math.floor((low + high) / 2);
    let bestRow = 0;
    for (let r = 1; r < m; r++) {
      if (mat[r][mid] > mat[bestRow][mid]) {
        bestRow = r;
      }
    }
    const val = mat[bestRow][mid];
    const left = mid > 0 ? mat[bestRow][mid - 1] : -1;
    const right = mid + 1 < n ? mat[bestRow][mid + 1] : -1;
    if (val > left && val > right) {
      return [bestRow, mid];
    }
    if (left > val) {
      high = mid - 1;
    } else {
      low = mid + 1;
    }
  }
  return [0, 0];
}
