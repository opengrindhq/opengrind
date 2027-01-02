function zigzagTraversal(grid) {
  const walk = [];
  for (let r = 0; r < grid.length; r++) {
    walk.push(...(r % 2 === 0 ? grid[r] : [...grid[r]].reverse()));
  }
  const kept = [];
  for (let i = 0; i < walk.length; i += 2) {
    kept.push(walk[i]);
  }
  return kept;
}
