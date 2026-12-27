/**
 * @param {string[][]} grid
 * @return {number}
 */
function minPushBox(grid) {
  const rows = grid.length, cols = grid[0].length;
  let start, box, target;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === 'S') start = [r, c];
      else if (grid[r][c] === 'B') box = [r, c];
      else if (grid[r][c] === 'T') target = [r, c];
    }
  }
  const isOpen = (r, c) => r >= 0 && r < rows && c >= 0 && c < cols && grid[r][c] !== '#';
  // fewest[boxR][boxC][r][c]: the pushes made when the box and the player first stand on those two cells, or -1.
  const cellsOf = (make) => Array.from({ length: rows }, () => Array.from({ length: cols }, make));
  const fewest = cellsOf(() => cellsOf(() => -1));
  const steps = [[-1, 0], [1, 0], [0, -1], [0, 1]];
  // A state is the box's cell and the player's cell. Walking keeps the level, a push starts the next one.
  let level = [[...box, ...start]];
  let pushes = 0;
  while (level.length > 0) {
    const upcoming = [];
    for (const [boxR, boxC, r, c] of level) {   // level grows as the player walks
      if (fewest[boxR][boxC][r][c] >= 0) continue;
      fewest[boxR][boxC][r][c] = pushes;
      if (boxR === target[0] && boxC === target[1]) return pushes;
      for (const [dr, dc] of steps) {
        const nr = r + dr, nc = c + dc;
        if (isOpen(nr, nc) && !(nr === boxR && nc === boxC) && fewest[boxR][boxC][nr][nc] < 0) {
          level.push([boxR, boxC, nr, nc]);
        }
      }
      if (Math.abs(boxR - r) + Math.abs(boxC - c) === 1) {   // the player can step into the box
        const slideR = 2 * boxR - r, slideC = 2 * boxC - c;   // the cell on the far side of the box
        if (isOpen(slideR, slideC)) upcoming.push([slideR, slideC, boxR, boxC]);
      }
    }
    level = upcoming;
    pushes++;
  }
  return -1;
}
