/**
 * @param {number[][]} grid1
 * @param {number[][]} grid2
 * @return {number}
 */
function countSubIslands(grid1, grid2) {
  const m = grid2.length, n = grid2[0].length;
  const seen = Array.from({ length: m }, () => new Array(n).fill(false));
  const moves = [[1, 0], [-1, 0], [0, 1], [0, -1]];
  let count = 0;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid2[r][c] === 0 || seen[r][c]) continue;
      // Walk the whole island with an explicit stack, so long islands don't exhaust the call stack.
      let isSub = true;
      seen[r][c] = true;
      const stack = [[r, c]];
      while (stack.length) {
        const [y, x] = stack.pop();
        if (grid1[y][x] === 0) isSub = false;
        for (const [dy, dx] of moves) {
          const ny = y + dy, nx = x + dx;
          if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid2[ny][nx] === 1 && !seen[ny][nx]) {
            seen[ny][nx] = true;
            stack.push([ny, nx]);
          }
        }
      }
      if (isSub) count++;
    }
  }
  return count;
}
