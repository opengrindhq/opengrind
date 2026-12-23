function rowAndMaximumOnes(mat) {
  let bestIndex = 0;
  let bestCount = -1;
  for (let index = 0; index < mat.length; index++) {
    const count = mat[index].reduce((sum, value) => sum + value, 0);
    if (count > bestCount) {
      bestIndex = index;
      bestCount = count;
    }
  }
  return [bestIndex, bestCount];
}
