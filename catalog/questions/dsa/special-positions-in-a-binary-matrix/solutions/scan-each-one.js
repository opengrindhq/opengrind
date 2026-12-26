// Read along row i, then down column j, for a 1 other than this one.
function isSpecial(mat, i, j) {
  for (let c = 0; c < mat[0].length; c++) {
    if (c !== j && mat[i][c] === 1) return false;
  }
  for (let r = 0; r < mat.length; r++) {
    if (r !== i && mat[r][j] === 1) return false;
  }
  return true;
}

function numSpecial(mat) {
  const m = mat.length, n = mat[0].length;
  let count = 0;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      if (mat[i][j] === 1 && isSpecial(mat, i, j)) count++;
    }
  }
  return count;
}
