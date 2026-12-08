function zigzagTraversal(grid) {
  const walk = [];
  grid.forEach((row, r) => {
    walk.push(...(r % 2 === 0 ? row : [...row].reverse()));
  });
  return walk.filter((_, i) => i % 2 === 0);
}
