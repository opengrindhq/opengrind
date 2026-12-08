function shiftGrid(grid, k) {
  const m = grid.length, n = grid[0].length;
  const total = m * n;
  const s = k % total;
  const shifted = new Array(total);
  let p = 0;
  for (const row of grid) {
    for (const v of row) {
      shifted[(p + s) % total] = v;
      p++;
    }
  }
  const out = [];
  for (let i = 0; i < m; i++) out.push(shifted.slice(i * n, (i + 1) * n));
  return out;
}
