function minimumOperations(grid) {
  const rows = grid.length, cols = grid[0].length;
  const counts = Array.from({ length: cols }, () => new Array(10).fill(0));
  for (const row of grid) {
    for (let j = 0; j < cols; j++) counts[j][row[j]]++;
  }
  let best = [];
  for (let v = 0; v < 10; v++) best.push(rows - counts[0][v]);
  for (let j = 1; j < cols; j++) {
    const order = [...Array(10).keys()].sort((a, b) => best[a] - best[b]);
    const [cheapest, runnerUp] = order;
    const next = [];
    for (let v = 0; v < 10; v++) {
      const other = v === cheapest ? runnerUp : cheapest;
      next.push(rows - counts[j][v] + best[other]);
    }
    best = next;
  }
  return Math.min(...best);
}
