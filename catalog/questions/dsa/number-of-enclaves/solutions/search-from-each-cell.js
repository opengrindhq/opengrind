function numEnclaves(grid) {
  const m = grid.length, n = grid[0].length;
  const land = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) land.push([r, c]);
    }
  }
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  let count = 0;
  for (const [r, c] of land) {
    // Search outward through land from this cell until some land cell lies on the edge.
    const seen = Array.from({ length: m }, () => new Array(n).fill(false));
    seen[r][c] = true;
    const queue = [[r, c]];
    let escaped = false;
    for (let head = 0; head < queue.length; head++) {
      const [y, x] = queue[head];
      if (y === 0 || y === m - 1 || x === 0 || x === n - 1) {
        escaped = true;
        break;
      }
      for (const [dy, dx] of steps) {
        const ny = y + dy, nx = x + dx;
        if (grid[ny][nx] === 1 && !seen[ny][nx]) {
          seen[ny][nx] = true;
          queue.push([ny, nx]);
        }
      }
    }
    if (!escaped) count++;
  }
  return count;
}
