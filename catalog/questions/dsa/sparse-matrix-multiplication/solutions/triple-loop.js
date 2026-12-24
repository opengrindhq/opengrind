function multiply(mat1, mat2) {
  const m = mat1.length, k = mat2.length, n = mat2[0].length;
  const res = Array.from({ length: m }, () => new Array(n).fill(0));
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      let total = 0;
      for (let x = 0; x < k; x++) {
        total += mat1[i][x] * mat2[x][j];
      }
      res[i][j] = total;
    }
  }
  return res;
}
