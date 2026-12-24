function minTotalDistance(grid) {
  const m = grid.length;
  const n = grid[0].length;
  const homes = [];
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      if (grid[r][c] === 1) homes.push([r, c]);
    }
  }
  let best = Infinity;
  for (let r = 0; r < m; r++) {
    for (let c = 0; c < n; c++) {
      let down = 0;
      let across = 0;
      for (const [hr, hc] of homes) {
        down += Math.abs(hr - r);
        across += Math.abs(hc - c);
      }
      const total = down + across;
      if (total < best) best = total;
    }
  }
  return best;
}
