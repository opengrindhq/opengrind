function balancedRowSubset(grid) {
  const firstRow = new Array(32).fill(-1);
  for (let i = 0; i < grid.length; i++) {
    let mask = 0;
    for (let j = 0; j < grid[i].length; j++) if (grid[i][j]) mask |= 1 << j;
    if (mask === 0) return [i];
    if (firstRow[mask] < 0) firstRow[mask] = i;
  }
  for (let a = 1; a < 32; a++) {
    for (let b = a + 1; b < 32; b++) {
      if (firstRow[a] >= 0 && firstRow[b] >= 0 && (a & b) === 0) {
        return [Math.min(firstRow[a], firstRow[b]), Math.max(firstRow[a], firstRow[b])];
      }
    }
  }
  return [];
}
