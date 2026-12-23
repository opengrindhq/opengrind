function updateMatrix(mat) {
  const m = mat.length, n = mat[0].length;
  const result = Array.from({ length: m }, () => new Array(n).fill(0));
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (mat[r][c] === 0) continue;
      const seen = Array.from({ length: m }, () => new Array(n).fill(false));
      seen[r][c] = true;
      let frontier = [[r, c]];
      let steps = 0;
      while (!frontier.some(([y, x]) => mat[y][x] === 0)) {
        steps++;
        const nxt = [];
        for (const [y, x] of frontier) {
          for (const [ny, nx] of [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]]) {
            if (ny >= 0 && ny < m && nx >= 0 && nx < n && !seen[ny][nx]) {
              seen[ny][nx] = true;
              nxt.push([ny, nx]);
            }
          }
        }
        frontier = nxt;
      }
      result[r][c] = steps;
    }
  }
  return result;
}
