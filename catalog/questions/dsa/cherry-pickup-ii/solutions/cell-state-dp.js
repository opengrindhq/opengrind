/**
 * @param {number[][]} grid
 * @return {number}
 */
function cherryPickup(grid) {
  const rows = grid.length, cols = grid[0].length;
  const unreachable = -1;  // cherry totals are never negative
  // best[a][b]: most cherries with the robots in columns a and b on the current row
  let best = Array.from({ length: cols }, () => new Array(cols).fill(unreachable));
  best[0][cols - 1] = grid[0][0] + grid[0][cols - 1];
  for (let row = 1; row < rows; row++) {
    const next = Array.from({ length: cols }, () => new Array(cols).fill(unreachable));
    for (let a = 0; a < cols; a++) {
      for (let b = 0; b < cols; b++) {
        let prev = unreachable;
        for (let x = Math.max(0, a - 1); x <= Math.min(cols - 1, a + 1); x++) {
          for (let y = Math.max(0, b - 1); y <= Math.min(cols - 1, b + 1); y++) {
            prev = Math.max(prev, best[x][y]);
          }
        }
        if (prev === unreachable) continue;
        const gain = a === b ? grid[row][a] : grid[row][a] + grid[row][b];
        next[a][b] = prev + gain;
      }
    }
    best = next;
  }
  let result = 0;
  for (const line of best) {
    for (const value of line) result = Math.max(result, value);
  }
  return result;
}
