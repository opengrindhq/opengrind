function multiply(mat1, mat2) {
  const m = mat1.length, k = mat1[0].length, n = mat2[0].length;
  const nonzero = [];
  for (let x = 0; x < k; x++) {
    nonzero.push([]);
    for (let j = 0; j < n; j++) {
      if (mat2[x][j] !== 0) nonzero[x].push([j, mat2[x][j]]);
    }
  }

  const res = Array.from({ length: m }, () => new Array(n).fill(0));
  for (let i = 0; i < m; i++) {
    for (let x = 0; x < k; x++) {
      const a = mat1[i][x];
      if (a === 0) continue;
      for (const [j, b] of nonzero[x]) {
        res[i][j] += a * b;
      }
    }
  }
  return res;
}
