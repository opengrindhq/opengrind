function numSpecial(mat) {
  const m = mat.length, n = mat[0].length;
  const rowOnes = new Array(m).fill(0);
  const colOnes = new Array(n).fill(0);
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      rowOnes[i] += mat[i][j];
      colOnes[j] += mat[i][j];
    }
  }
  let count = 0;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      if (mat[i][j] === 1 && rowOnes[i] === 1 && colOnes[j] === 1) count++;
    }
  }
  return count;
}
