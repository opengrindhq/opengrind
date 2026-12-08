function diagonalSort(mat) {
  const m = mat.length;
  const n = mat[0].length;
  const diagonals = new Map();

  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      const key = r - c;
      if (!diagonals.has(key)) {
        diagonals.set(key, []);
      }
      diagonals.get(key).push(mat[r][c]);
    }
  }

  for (const list of diagonals.values()) {
    list.sort((a, b) => b - a);
  }

  const result = Array.from({ length: m }, () => new Array(n));
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      result[r][c] = diagonals.get(r - c).pop();
    }
  }

  return result;
}
