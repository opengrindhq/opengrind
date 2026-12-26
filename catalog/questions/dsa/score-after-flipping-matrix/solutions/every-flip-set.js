function matrixScore(grid) {
  const m = grid.length, n = grid[0].length;
  let best = 0;
  // Bit i of rowMask says whether row i is flipped, and bit j of colMask does the same for column j.
  for (let rowMask = 0; rowMask < 1 << m; rowMask++) {
    let rowBest = 0;
    for (let colMask = 0; colMask < 1 << n; colMask++) {
      let total = 0;
      for (let i = 0; i < m; i++) {
        const rowFlip = (rowMask >> i) & 1;
        for (let j = 0; j < n; j++) {
          const bit = grid[i][j] ^ rowFlip ^ ((colMask >> j) & 1);
          total += bit << (n - 1 - j);
        }
      }
      rowBest = Math.max(rowBest, total);
    }
    best = Math.max(best, rowBest);
  }
  return best;
}
