function isToeplitzMatrix(matrix) {
  // Column minus row is the same for every cell on one diagonal, so it names the diagonal.
  const diagonals = new Map();
  for (let i = 0; i < matrix.length; i++) {
    for (let j = 0; j < matrix[i].length; j++) {
      const d = j - i;
      if (!diagonals.has(d)) {
        diagonals.set(d, []);
      }
      diagonals.get(d).push(matrix[i][j]);
    }
  }
  for (const [d, values] of diagonals) {
    for (const a of values) {
      for (const b of values) {
        if (a !== b) {
          return false;
        }
      }
    }
  }
  return true;
}
