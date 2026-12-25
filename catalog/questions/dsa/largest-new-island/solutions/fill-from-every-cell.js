function largestNewIsland(grid) {
  const rows = grid.length, cols = grid[0].length;

  // A cell is free when it is water and none of its eight neighbours is land.
  function isFree(r, c) {
    if (grid[r][c] === 1) return false;
    for (let dr = -1; dr <= 1; dr++) {
      for (let dc = -1; dc <= 1; dc++) {
        const y = r + dr, x = c + dc;
        if (y >= 0 && y < rows && x >= 0 && x < cols && grid[y][x] === 1) return false;
      }
    }
    return true;
  }

  let best = 0;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (!isFree(r, c)) continue;
      // A fresh walk from every free cell, with no memory shared between walks.
      const seen = new Set([r * cols + c]);   // each cell as row * cols + column
      const stack = [[r, c]];
      while (stack.length > 0) {
        const [y, x] = stack.pop();
        for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
          if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && !seen.has(ny * cols + nx) && isFree(ny, nx)) {
            seen.add(ny * cols + nx);
            stack.push([ny, nx]);
          }
        }
      }
      best = Math.max(best, seen.size);
    }
  }
  return best;
}
