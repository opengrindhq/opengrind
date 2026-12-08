function maxEqualRowsAfterFlips(matrix) {
  const counts = new Map();
  let best = 0;
  for (const row of matrix) {
    const label = row.map((cell) => cell ^ row[0]).join(',');
    const count = (counts.get(label) || 0) + 1;
    counts.set(label, count);
    best = Math.max(best, count);
  }
  return best;
}
