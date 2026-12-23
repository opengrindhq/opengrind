function matrixMedian(matrix) {
  const cells = [];
  for (const row of matrix) for (const value of row) cells.push(value);
  const values = [...cells].sort((a, b) => a - b);
  const middle = Math.floor(values.length / 2); // positions count from 0, and the number of cells is odd
  return values[middle];
}
