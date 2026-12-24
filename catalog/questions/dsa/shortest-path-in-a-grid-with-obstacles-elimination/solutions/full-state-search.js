function shortestPath(grid, k) {
  const m = grid.length;
  const n = grid[0].length;
  const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  const seen = new Set([0]);  // row, column and removals used, packed into one number
  const queue = [[0, 0, 0, 0]];  // row, column, removals used, steps
  let head = 0;
  while (head < queue.length) {
    const [r, c, used, steps] = queue[head++];
    if (r === m - 1 && c === n - 1) return steps;
    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = c + dc;
      if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
      const nu = used + grid[nr][nc];
      if (nu > k) continue;
      const key = (nr * n + nc) * (k + 1) + nu;
      if (seen.has(key)) continue;
      seen.add(key);
      queue.push([nr, nc, nu, steps + 1]);
    }
  }
  return -1;
}
