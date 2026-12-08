function gridGame(grid) {
  const n = grid[0].length;
  let topRight = grid[0].reduce((sum, v) => sum + v, 0);
  let bottomLeft = 0;
  let best = Infinity;
  for (let j = 0; j < n; j++) {
    topRight -= grid[0][j];
    best = Math.min(best, Math.max(topRight, bottomLeft));
    bottomLeft += grid[1][j];
  }
  return best;
}
