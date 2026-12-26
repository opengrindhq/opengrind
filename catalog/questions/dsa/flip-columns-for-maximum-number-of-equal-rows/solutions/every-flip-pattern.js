function maxEqualRowsAfterFlips(matrix) {
  const n = matrix[0].length;
  let best = 0;
  // Try every set of columns to flip: bit j of mask means column j is flipped.
  for (let mask = 0; mask < 2 ** n; mask++) {
    const chosen = [];
    for (let j = 0; j < n; j++) {
      if (Math.floor(mask / 2 ** j) % 2 === 1) chosen.push(j);
    }
    const flipped = matrix.map((row) => [...row]);
    for (const row of flipped) {
      for (const j of chosen) row[j] ^= 1;
    }
    let constant = 0;
    for (const row of flipped) {
      if (row.every((cell) => cell === row[0])) constant++;
    }
    best = Math.max(best, constant);
  }
  return best;
}
