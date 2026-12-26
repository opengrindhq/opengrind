function diagonalSum(mat) {
  const n = mat.length;
  let total = 0;
  for (let r = 0; r < n; r++) {
    for (let c = 0; c < n; c++) {
      const value = mat[r][c];
      const onFirst = r === c;
      const onSecond = r + c === n - 1;
      // One test for both diagonals, so a cell on both is still added once.
      if (onFirst || onSecond) {
        total += value;
      }
    }
  }
  return total;
}
