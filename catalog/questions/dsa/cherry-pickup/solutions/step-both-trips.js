function cherryPickup(grid) {
  const n = grid.length;
  if (grid[0][0] === -1 || grid[n - 1][n - 1] === -1) return 0;
  const NEG = -1000000000;
  const table = () => Array.from({ length: n }, () => new Array(n).fill(NEG));
  let best = table();
  best[0][0] = grid[0][0];
  for (let t = 1; t <= 2 * n - 2; t++) {
    const nxt = table();
    const lo = Math.max(0, t - n + 1), hi = Math.min(n - 1, t);
    for (let r1 = lo; r1 <= hi; r1++) {
      const c1 = t - r1;
      if (grid[r1][c1] === -1) continue;
      for (let r2 = r1; r2 <= hi; r2++) {
        const c2 = t - r2;
        if (grid[r2][c2] === -1) continue;
        let prev = NEG;
        for (const p1 of [r1, r1 - 1]) {
          for (const p2 of [r2, r2 - 1]) {
            if (p1 >= 0 && p2 >= 0) prev = Math.max(prev, best[p1][p2]);
          }
        }
        if (prev === NEG) continue;
        nxt[r1][r2] = prev + grid[r1][c1] + (r1 !== r2 ? grid[r2][c2] : 0);
      }
    }
    best = nxt;
  }
  return Math.max(best[n - 1][n - 1], 0);
}
