function countNegatives(grid) {
  const cols = grid[0].length;
  let col = cols - 1;
  let total = 0;
  for (const row of grid) {
    while (col >= 0 && row[col] < 0) {
      col--;
    }
    total += cols - 1 - col;
  }
  return total;
}
