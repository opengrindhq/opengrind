function minDays(grid) {
  let islands = findIslands(grid);
  if (islands.length !== 1) {
    return 0;
  }
  const rows = grid.length, cols = grid[0].length;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === 1) {
        const flipped = grid.map((row) => row.slice());
        flipped[r][c] = 0;
        islands = findIslands(flipped);
        if (islands.length !== 1) { // two or more, or none at all
          return 1;
        }
      }
    }
  }
  // The first land cell has at most two land neighbours, so two days always do it.
  return 2;
}

function findIslands(grid) {
  const rows = grid.length, cols = grid[0].length;
  const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
  const islands = []; // the cells of each island
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === 1 && !seen[r][c]) {
        seen[r][c] = true;
        const cells = [[r, c]];
        for (const [y, x] of cells) { // the list grows as the walk finds new cells
          for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] === 1 && !seen[ny][nx]) {
              seen[ny][nx] = true;
              cells.push([ny, nx]);
            }
          }
        }
        islands.push(cells);
      }
    }
  }
  return islands;
}
