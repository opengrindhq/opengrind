function shiftGrid(grid, k) {
  const m = grid.length, n = grid[0].length;
  const total = m * n;
  const s = k % total;

  const flat = [];
  for (const row of grid) {
    for (const value of row) flat.push(value);
  }

  const shifted = new Array(total);
  for (let p = 0; p < total; p++) {
    const target = p + s;
    const place = target % total;
    shifted[place] = flat[p];
  }

  const out = [];
  for (let i = 0; i < m; i++) out.push(shifted.slice(i * n, (i + 1) * n));
  return out;
}
