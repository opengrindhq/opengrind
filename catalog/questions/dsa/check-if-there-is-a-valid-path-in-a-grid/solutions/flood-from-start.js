function hasValidPath(grid) {
  const DR = [-1, 1, 0, 0];
  const DC = [0, 0, -1, 1];
  const BIT = [1, 2, 4, 8];
  const OPP = [1, 0, 3, 2];
  const OPEN = [0, 12, 3, 6, 10, 5, 9];
  const m = grid.length, n = grid[0].length;
  const seen = Array.from({ length: m }, () => new Array(n).fill(false));
  const stack = [[0, 0]];
  seen[0][0] = true;
  while (stack.length > 0) {
    const [r, c] = stack.pop();
    if (r === m - 1 && c === n - 1) return true;
    for (let d = 0; d < 4; d++) {
      if (!(OPEN[grid[r][c]] & BIT[d])) continue;
      const nr = r + DR[d], nc = c + DC[d];
      if (nr < 0 || nc < 0 || nr >= m || nc >= n || seen[nr][nc]) continue;
      if (!(OPEN[grid[nr][nc]] & BIT[OPP[d]])) continue;
      seen[nr][nc] = true;
      stack.push([nr, nc]);
    }
  }
  return false;
}
