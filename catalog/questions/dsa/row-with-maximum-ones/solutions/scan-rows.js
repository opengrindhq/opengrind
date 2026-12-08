function rowAndMaximumOnes(mat) {
  let bestIndex = 0;
  let bestCount = -1;
  for (let row = 0; row < mat.length; row++) {
    const count = mat[row].reduce((sum, value) => sum + value, 0);
    if (count > bestCount) {
      bestIndex = row;
      bestCount = count;
    }
  }
  return [bestIndex, bestCount];
}
