function countNegatives(grid) {
  const cols = grid[0].length;
  let total = 0;
  for (const row of grid) {
    let lo = 0; // the row's negatives start somewhere from lo to hi
    let hi = cols;
    while (lo < hi) {
      const mid = Math.floor((lo + hi) / 2);
      const value = row[mid];
      if (value < 0) {
        hi = mid;
      } else {
        lo = mid + 1;
      }
    }
    const count = cols - lo;
    total += count;
  }
  return total;
}
