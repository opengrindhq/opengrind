function minDays(grid) {
  const land = [];
  for (let r = 0; r < grid.length; r++) {
    for (let c = 0; c < grid[0].length; c++) {
      if (grid[r][c] === 1) {
        land.push([r, c]);
      }
    }
  }
  for (let days = 0; days <= land.length; days++) {
    if (tryDays(grid, land, days, 0, [])) {
      return days;
    }
  }
  return land.length;
}

// Try every set of `days` land cells that starts with the ones already picked.
function tryDays(grid, land, days, start, picked) {
  if (picked.length === days) {
    const flipped = grid.map((row) => row.slice());
    for (const [r, c] of picked) {
      flipped[r][c] = 0;
    }
    const islands = findIslands(flipped);
    return islands.length !== 1;
  }
  for (let i = start; i < land.length; i++) {
    picked.push(land[i]);
    if (tryDays(grid, land, days, i + 1, picked)) {
      return true;
    }
    picked.pop();
  }
  return false;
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
