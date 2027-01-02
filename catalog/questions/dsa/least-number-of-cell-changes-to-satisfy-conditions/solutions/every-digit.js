function minimumOperations(grid) {
  const rows = grid.length, cols = grid[0].length;
  // changes[j][v]: how many cells of column j must change to make it all v.
  const changes = Array.from({ length: cols }, () => new Array(10).fill(rows));
  for (const row of grid) {
    for (let col = 0; col < cols; col++) changes[col][row[col]]--;
  }

  function fewestFrom(j, before) {
    if (j === cols) return 0;
    let fewest = rows * cols;
    for (let v = 0; v < 10; v++) {
      if (v !== before) fewest = Math.min(fewest, changes[j][v] + fewestFrom(j + 1, v));
    }
    return fewest;
  }

  return fewestFrom(0, -1);
}
