function countNegatives(grid) {
  const cols = grid[0].length;
  let total = 0;
  for (const row of grid) {
    let count = 0; // negatives in this row
    for (let col = 0; col < cols; col++) {
      if (row[col] < 0) {
        count++;
      }
    }
    total += count;
  }
  return total;
}
