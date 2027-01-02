function minimumOperations(grid) {
  const rows = grid.length, cols = grid[0].length;
  // changes[j][v]: how many cells of column j must change to make it all v.
  const changes = Array.from({ length: cols }, () => new Array(10).fill(rows));
  for (const row of grid) {
    for (let col = 0; col < cols; col++) changes[col][row[col]]--;
  }
  // best[v]: fewest changes for the columns so far, when the latest column is all v.
  let best = changes[0];
  for (let j = 1; j < cols; j++) {
    const order = [...Array(10).keys()].sort((a, b) => best[a] - best[b]);
    const [cheapest, runnerUp] = order;
    const next = [];
    for (let v = 0; v < 10; v++) {
      const other = v === cheapest ? runnerUp : cheapest;
      next.push(changes[j][v] + best[other]);
    }
    best = next;
  }
  const last = best.indexOf(Math.min(...best));
  return best[last];
}
