function minDays(grid) {
  if (countIslands(grid) !== 1) {
    return 0;
  }
  const rows = grid.length, cols = grid[0].length;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === 1) {
        const flipped = grid.map((row) => row.slice());
        flipped[r][c] = 0;
        if (countIslands(flipped) !== 1) {
          return 1;
        }
      }
    }
  }
  return 2;
}

function countIslands(grid) {
  const rows = grid.length, cols = grid[0].length;
  const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
  let islands = 0;
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      if (grid[r][c] === 1 && !seen[r][c]) {
        islands++;
        seen[r][c] = true;
        const queue = [[r, c]];
        for (let head = 0; head < queue.length; head++) {
          const [y, x] = queue[head];
          for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] === 1 && !seen[ny][nx]) {
              seen[ny][nx] = true;
              queue.push([ny, nx]);
            }
          }
        }
      }
    }
  }
  return islands;
}
