function numSpecial(mat) {
  const m = mat.length, n = mat[0].length;
  const rowOnes = new Array(m).fill(0);
  const colOnes = new Array(n).fill(0);
  // First pass: each 1 adds one to its row's count and one to its column's.
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      rowOnes[i] += mat[i][j];
      colOnes[j] += mat[i][j];
    }
  }
  // Second pass: a 1 is special when both of its counts are only itself.
  let count = 0;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      if (mat[i][j] === 1) {
        const inRow = rowOnes[i], inCol = colOnes[j];
        if (inRow === 1 && inCol === 1) count++;
      }
    }
  }
  return count;
}
