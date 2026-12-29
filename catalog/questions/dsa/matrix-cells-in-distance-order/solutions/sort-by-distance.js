function allCellsDistOrder(rows, cols, rCenter, cCenter) {
  const cells = [];
  for (let r = 0; r < rows; r++) {
    for (let c = 0; c < cols; c++) {
      const distance = Math.abs(r - rCenter) + Math.abs(c - cCenter);
      cells.push([distance, r, c]);
    }
  }
  // Nearest first. The sort is stable, so cells at the same distance stay in row order.
  cells.sort((a, b) => a[0] - b[0]);
  const answer = [];
  for (const [distance, r, c] of cells) {
    answer.push([r, c]);
  }
  return answer;
}
