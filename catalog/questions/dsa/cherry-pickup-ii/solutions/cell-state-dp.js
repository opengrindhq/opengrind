/**
 * @param {number[][]} grid
 * @return {number}
 */
function cherryPickup(grid) {
  const rows = grid.length, cols = grid[0].length;
  const unreachable = -1;  // cherry totals are never negative
  // best[a][b]: most cherries with the robots in columns a and b on the current row
  let best = Array.from({ length: cols }, () => new Array(cols).fill(unreachable));
  const start = grid[0][0] + grid[0][cols - 1];
  best[0][cols - 1] = start;
  for (let row = 1; row < rows; row++) {
    const filled = Array.from({ length: cols }, () => new Array(cols).fill(unreachable));
    for (let a = 0; a < cols; a++) {
      const aFrom = Math.max(0, a - 1), aTo = Math.min(cols - 1, a + 1);
      for (let b = 0; b < cols; b++) {
        const bFrom = Math.max(0, b - 1), bTo = Math.min(cols - 1, b + 1);
        let prev = unreachable;
        for (let x = aFrom; x <= aTo; x++) {
          for (let y = bFrom; y <= bTo; y++) prev = Math.max(prev, best[x][y]);
        }
        if (prev === unreachable) continue;
        const gain = a === b ? grid[row][a] : grid[row][a] + grid[row][b];
        const total = prev + gain;
        filled[a][b] = total;
      }
    }
    best = filled;
  }
  let result = 0;
  for (const line of best) {
    for (const value of line) result = Math.max(result, value);
  }
  return result;
}
