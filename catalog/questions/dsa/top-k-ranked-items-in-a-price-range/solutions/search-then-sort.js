function highestRankedKItems(grid, pricing, start, k) {
  const m = grid.length;
  const n = grid[0].length;
  const [low, high] = pricing;
  const dist = Array.from({ length: m }, () => new Array(n).fill(-1));
  dist[start[0]][start[1]] = 0;
  const queue = [[start[0], start[1]]];
  let head = 0;
  const found = [];
  while (head < queue.length) {
    const [r, c] = queue[head++];
    const steps = dist[r][c];
    const price = grid[r][c];
    if (price >= low && price <= high) found.push([steps, price, r, c]);
    for (const [nr, nc] of [[r - 1, c], [r + 1, c], [r, c - 1], [r, c + 1]]) {
      if (nr >= 0 && nr < m && nc >= 0 && nc < n && grid[nr][nc] !== 0 && dist[nr][nc] < 0) {
        dist[nr][nc] = steps + 1;
        queue.push([nr, nc]);
      }
    }
  }
  found.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2] || a[3] - b[3]);
  const result = [];
  for (let i = 0; i < Math.min(k, found.length); i++) {
    const [, , row, col] = found[i];
    result.push([row, col]);
  }
  return result;
}
