function cutOffTree(forest) {
  if (forest[0][0] === 0) return -1;
  const m = forest.length;
  const n = forest[0].length;
  const trees = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (forest[r][c] > 1) trees.push([forest[r][c], r, c]);
    }
  }
  trees.sort((a, b) => a[0] - b[0]);
  const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];

  function bfs(steps, sr, sc, tr, tc) {
    steps[sr][sc] = 0;
    if (sr === tr && sc === tc) return 0;
    const queue = [[sr, sc]];
    for (let head = 0; head < queue.length; head++) {
      const [r, c] = queue[head];
      for (const [dr, dc] of dirs) {
        const nr = r + dr;
        const nc = c + dc;
        if (nr >= 0 && nr < m && nc >= 0 && nc < n && forest[nr][nc] !== 0 && steps[nr][nc] === -1) {
          steps[nr][nc] = steps[r][c] + 1;
          if (nr === tr && nc === tc) return steps[nr][nc];
          queue.push([nr, nc]);
        }
      }
    }
    return -1;
  }

  let total = 0;
  let cr = 0;
  let cc = 0;
  for (const [, tr, tc] of trees) {
    const steps = Array.from({ length: m }, () => Array(n).fill(-1));
    const leg = bfs(steps, cr, cc, tr, tc);
    if (leg === -1) return -1;
    total += leg;
    cr = tr;
    cc = tc;
  }
  return total;
}
