function shortestDistance(grid) {
  const m = grid.length, n = grid[0].length;
  const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
  let buildings = 0;
  for (const row of grid) for (const value of row) if (value === 1) buildings++;
  let best = -1;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] !== 0) continue;
      const seen = new Set([r * n + c]);
      const found = new Map(); // each building met, with its distance from (r, c)
      let total = 0;
      const queue = [[r, c, 0]];
      for (const [x, y, steps] of queue) { // front to back, while new cells join the back
        for (let k = 0; k < 4; k++) {
          const nx = x + dr[k], ny = y + dc[k], id = nx * n + ny;
          if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
          if (grid[nx][ny] === 1 && !found.has(id)) {
            found.set(id, steps + 1); // a building is met, never walked through
            total += steps + 1;
          } else if (grid[nx][ny] === 0 && !seen.has(id)) {
            seen.add(id);
            queue.push([nx, ny, steps + 1]);
          }
        }
      }
      if (found.size === buildings && (best === -1 || total < best)) best = total;
    }
  }
  return best;
}
