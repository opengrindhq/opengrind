function collect(mat, groups) {
  for (let r = 0; r < mat.length; r++) {
    for (let c = 0; c < mat[0].length; c++) {
      const key = r - c; // the same for every cell on one diagonal
      if (!groups.has(key)) {
        groups.set(key, []);
      }
      groups.get(key).push(mat[r][c]);
    }
  }
}

function order(diagonals) {
  for (const d of diagonals.values()) {
    d.sort((a, b) => b - a); // smallest last, where pop() takes it
  }
}

function diagonalSort(mat) {
  const m = mat.length;
  const n = mat[0].length;
  const diagonals = new Map();
  collect(mat, diagonals);
  order(diagonals);

  const result = Array.from({ length: m }, () => new Array(n));
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      const key = r - c;
      const value = diagonals.get(key).pop();
      result[r][c] = value;
    }
  }

  return result;
}
