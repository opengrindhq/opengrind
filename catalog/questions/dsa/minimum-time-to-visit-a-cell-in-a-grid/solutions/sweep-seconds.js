function minimumTime(grid) {
  const m = grid.length, n = grid[0].length;
  let limit = 0;
  for (const row of grid) for (const value of row) limit = Math.max(limit, value);
  limit += 2 * m * n + 2;
  const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
  // reach: every cell you could be standing on at second t.
  let reach = [[0, 0]];
  // added[r][c]: the last second the cell was put in a set, so it goes in once.
  const added = Array.from({ length: m }, () => new Array(n).fill(-1));
  added[0][0] = 0;
  for (let t = 0; t < limit; t++) {
    if (added[m - 1][n - 1] === t) return t;
    const step = t + 1; // every move lands one second later
    const nxt = [];
    for (const [r, c] of reach) {
      for (let d = 0; d < 4; d++) {
        const nr = r + dr[d], nc = c + dc[d];
        if (nr < 0 || nr >= m || nc < 0 || nc >= n) continue;
        if (grid[nr][nc] <= step && added[nr][nc] !== step) {
          added[nr][nc] = step;
          nxt.push([nr, nc]);
        }
      }
    }
    if (nxt.length === 0) return -1; // nowhere to step, and you can't stay
    reach = nxt;
  }
  return -1;
}
