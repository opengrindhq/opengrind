function numEnclaves(grid) {
  const m = grid.length, n = grid[0].length;
  const reached = Array.from({ length: m }, () => new Array(n).fill(false));
  const queue = [];
  // Land on the edge can walk off in one step, so all of it is reached at the start.
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      const onEdge = r === 0 || r === m - 1 || c === 0 || c === n - 1;
      if (onEdge && grid[r][c] === 1) {
        reached[r][c] = true;
        queue.push([r, c]);
      }
    }
  }
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let head = 0; head < queue.length; head++) {
    const [y, x] = queue[head];
    // Land on one of its four sides, not reached yet, can walk off through this cell.
    for (const [dy, dx] of steps) {
      const ny = y + dy, nx = x + dx;
      if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] === 1 && !reached[ny][nx]) {
        reached[ny][nx] = true;
        queue.push([ny, nx]);
      }
    }
  }
  let count = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1 && !reached[r][c]) count++;
    }
  }
  return count;
}
