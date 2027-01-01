function balancedRowSubset(grid) {
  const firstRow = new Array(32).fill(-1);
  const masks = [];
  for (let i = 0; i < grid.length; i++) {
    let mask = 0;
    for (let j = 0; j < grid[i].length; j++) if (grid[i][j]) mask |= 1 << j;
    if (mask === 0) return [i];
    if (firstRow[mask] < 0) {
      firstRow[mask] = i;
      masks.push(mask);
    }
  }
  for (let x = 0; x < masks.length; x++) {
    for (let y = x + 1; y < masks.length; y++) {
      const upper = firstRow[masks[x]];
      const lower = firstRow[masks[y]];
      const shared = masks[x] & masks[y];
      if (shared === 0) return [upper, lower];
    }
  }
  return [];
}
