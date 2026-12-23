/**
 * @param {number[][]} grid
 * @return {number}
 */
function cherryPickup(grid) {
  const rows = grid.length, cols = grid[0].length;

  // The most cherries from this row down, with the robots in columns a and b.
  function walk(row, a, b) {
    const here = a === b ? grid[row][a] : grid[row][a] + grid[row][b];
    if (row === rows - 1) return here;
    let below = 0;
    for (let x = Math.max(0, a - 1); x <= Math.min(cols - 1, a + 1); x++) {
      for (let y = Math.max(0, b - 1); y <= Math.min(cols - 1, b + 1); y++) {
        below = Math.max(below, walk(row + 1, x, y));
      }
    }
    const total = here + below;
    return total;
  }

  const answer = walk(0, 0, cols - 1);
  return answer;
}
