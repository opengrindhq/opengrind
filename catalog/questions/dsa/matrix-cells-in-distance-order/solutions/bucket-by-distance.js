function allCellsDistOrder(rows, cols, rCenter, cCenter) {
  // The largest possible distance is corner to corner: rows - 1 plus cols - 1 steps.
  const buckets = Array.from({ length: rows + cols - 1 }, () => []);
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const rowGap = Math.abs(r - rCenter);
      const colGap = Math.abs(c - cCenter);
      const distance = rowGap + colGap;
      buckets[distance].push([r, c]);
    }
  }
  const answer = [];
  for (const bucket of buckets) {
    answer.push(...bucket);
  }
  return answer;
}
