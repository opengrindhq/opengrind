function minPathCost(grid, moveCost) {
  const m = grid.length;
  const n = grid[0].length;
  let cost = grid[0].slice(); // a walk that stops in the top row is just that cell
  for (let r = 1; r < m; r++) {
    const above = cost; // the least total of a walk down to each cell of the row above
    cost = new Array(n).fill(0);
    for (let j = 0; j < n; j++) {
      let cheapest = Infinity;
      for (let i = 0; i < n; i++) {
        const value = grid[r - 1][i];
        const price = moveCost[value][j]; // set by the value left and the column landed in
        const wayIn = above[i] + price;
        cheapest = Math.min(cheapest, wayIn);
      }
      cost[j] = cheapest + grid[r][j];
    }
  }
  const answer = Math.min(...cost);
  return answer;
}
