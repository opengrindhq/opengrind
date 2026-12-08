function cutOffTree(forest) {
  if (!forest || forest.length === 0 || forest[0].length === 0 || forest[0][0] === 0) {
    return -1;
  }

  const m = forest.length;
  const n = forest[0].length;
  const trees = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (forest[r][c] > 1) {
        trees.push([forest[r][c], r, c]);
      }
    }
  }
  trees.sort((a, b) => a[0] - b[0]);

  function bfs(sr, sc, tr, tc) {
    if (sr === tr && sc === tc) return 0;
    const visited = Array.from({ length: m }, () => Array(n).fill(false));
    visited[sr][sc] = true;
    const q = [[sr, sc, 0]];
    let head = 0;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];

    while (head < q.length) {
      const [r, c, d] = q[head++];
      for (const [dr, dc] of dirs) {
        const nr = r + dr;
        const nc = c + dc;
        if (nr >= 0 && nr < m && nc >= 0 && nc < n && !visited[nr][nc] && forest[nr][nc] !== 0) {
          if (nr === tr && nc === tc) return d + 1;
          visited[nr][nc] = true;
          q.push([nr, nc, d + 1]);
        }
      }
    }
    return -1;
  }

  let cr = 0;
  let cc = 0;
  let total = 0;

  for (const [, tr, tc] of trees) {
    const d = bfs(cr, cc, tr, tc);
    if (d === -1) return -1;
    total += d;
    cr = tr;
    cc = tc;
  }

  return total;
}
