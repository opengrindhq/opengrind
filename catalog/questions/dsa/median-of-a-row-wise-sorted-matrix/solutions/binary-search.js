function matrixMedian(matrix) {
  const rows = matrix.length, cols = matrix[0].length;
  const need = Math.floor((rows * cols + 1) / 2);
  let low = matrix[0][0], high = matrix[0][cols - 1];
  for (const row of matrix) {
    low = Math.min(low, row[0]);
    high = Math.max(high, row[cols - 1]);
  }
  const countAtMost = (row, x) => {
    let lo = 0, hi = row.length;
    while (lo < hi) {
      const m = (lo + hi) >> 1;
      if (row[m] <= x) lo = m + 1;
      else hi = m;
    }
    return lo;
  };
  while (low < high) {
    const mid = Math.floor((low + high) / 2);
    let count = 0;
    for (const row of matrix) count += countAtMost(row, mid);
    if (count >= need) high = mid;
    else low = mid + 1;
  }
  return low;
}
