function diagonalSum(mat) {
  const n = mat.length;
  let total = 0;
  for (let i = 0; i < n; i++) {
    const mirror = n - 1 - i;
    const first = mat[i][i];
    const second = mat[i][mirror];
    total += first + second;
  }
  // For an odd size, the middle cell was added once for each diagonal.
  if (n % 2 === 1) {
    const middle = Math.floor(n / 2);
    const shared = mat[middle][middle];
    total -= shared;
  }
  return total;
}
