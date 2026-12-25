function maxEqualRowsAfterFlips(matrix) {
  let best = 0;
  for (const a of matrix) {
    // The columns to flip so that every cell of a equals its first cell.
    const flips_a = a.map((x) => x ^ a[0]);
    let count = 0;
    for (const b of matrix) {
      const flips_b = b.map((y) => y ^ b[0]);
      if (flips_a.every((flip, j) => flip === flips_b[j])) count++;
    }
    best = Math.max(best, count);
  }
  return best;
}
