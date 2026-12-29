function minMovesToCaptureTheQueen(a, b, c, d, e, f) {
  const between = (x, lo, hi) => Math.min(lo, hi) < x && x < Math.max(lo, hi);

  // The rook needs the queen's row or column, without the bishop on that line between them.
  const bishopColBetween = between(d, b, f);
  const rowClear = a === e && !(c === a && bishopColBetween);
  const bishopRowBetween = between(c, a, e);
  const columnClear = b === f && !(d === b && bishopRowBetween);

  // The bishop needs a diagonal of the queen: as many rows away as columns, without the rook between them.
  const rowsAway = Math.abs(c - e);
  const colsAway = Math.abs(d - f);
  const rookRowBetween = between(a, c, e);
  const rookOnDiagonal = (a - c) * (f - d) === (b - d) * (e - c);
  const diagonalClear = rowsAway === colsAway && !(rookOnDiagonal && rookRowBetween);

  // With no clear line, one move always opens one, and the next move captures.
  const moves = rowClear || columnClear || diagonalClear ? 1 : 2;
  return moves;
}
