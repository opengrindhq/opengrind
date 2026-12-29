function minPathCost(grid, moveCost) {
  const m = grid.length;
  const n = grid[0].length;

  // The least total from the cell in row r that holds value, down to the bottom row.
  function cheapestFrom(r, value) {
    if (r === m - 1) return value;
    let wayOn = Infinity;
    for (let j = 0; j < n; j++) {
      const price = moveCost[value][j];
      wayOn = Math.min(wayOn, price + cheapestFrom(r + 1, grid[r + 1][j]));
    }
    const total = value + wayOn;
    return total;
  }

  const answer = Math.min(...grid[0].map((value) => cheapestFrom(0, value)));
  return answer;
}
