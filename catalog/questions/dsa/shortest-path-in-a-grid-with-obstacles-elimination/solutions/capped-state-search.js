function shortestPath(grid, k) {
  const m = grid.length;
  const n = grid[0].length;
  // A route that only goes down and right has m + n - 3 cells between the corners. More removals never help.
  const limit = Math.max(0, Math.min(k, m + n - 3));
  const width = limit + 1;
  const seen = new Uint8Array(m * n * width);
  const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  const queue = [[0, 0, 0, 0]];  // row, column, removals used, steps
  let head = 0;
  seen[0] = 1;
  while (head < queue.length) {
    const [r, c, used, steps] = queue[head++];
    if (r === m - 1 && c === n - 1) return steps;
    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = c + dc;
      if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
      const nu = used + grid[nr][nc];
      if (nu > limit) continue;
      const key = (nr * n + nc) * width + nu;
      if (seen[key]) continue;
      seen[key] = 1;
      queue.push([nr, nc, nu, steps + 1]);
    }
  }
  return -1;
}
