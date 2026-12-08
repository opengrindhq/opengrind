function numEnclaves(grid) {
  const m = grid.length, n = grid[0].length;
  const reached = Array.from({ length: m }, () => new Array(n).fill(false));
  const queue = [];
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      const onEdge = i === 0 || i === m - 1 || j === 0 || j === n - 1;
      if (onEdge && grid[i][j] === 1) {
        reached[i][j] = true;
        queue.push([i, j]);
      }
    }
  }
  const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  for (let head = 0; head < queue.length; head++) {
    const [i, j] = queue[head];
    for (const [di, dj] of steps) {
      const a = i + di, b = j + dj;
      if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] === 1 && !reached[a][b]) {
        reached[a][b] = true;
        queue.push([a, b]);
      }
    }
  }
  let count = 0;
  for (let i = 0; i < m; i++) {
    for (let j = 0; j < n; j++) {
      if (grid[i][j] === 1 && !reached[i][j]) count++;
    }
  }
  return count;
}
