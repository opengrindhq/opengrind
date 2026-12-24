function isToeplitzMatrix(matrix) {
  // The top row and the left column have no cell before them on their diagonal, so start at 1.
  for (let i = 1; i < matrix.length; i++) {
    for (let j = 1; j < matrix[i].length; j++) {
      const before = matrix[i - 1][j - 1];
      const value = matrix[i][j];
      if (value !== before) {
        return false;
      }
    }
  }
  return true;
}
