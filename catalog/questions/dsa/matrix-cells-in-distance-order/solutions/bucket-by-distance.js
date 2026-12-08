function allCellsDistOrder(rows, cols, rCenter, cCenter) {
  const buckets = Array.from({ length: rows + cols - 1 }, () => []);
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      buckets[Math.abs(r - rCenter) + Math.abs(c - cCenter)].push([r, c]);
    }
  }
  return buckets.flat();
}
