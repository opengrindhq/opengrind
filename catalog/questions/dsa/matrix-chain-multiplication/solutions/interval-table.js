function minMultiplications(dims) {
  const count = dims.length - 1;
  // best[i][j]: the cheapest way to multiply matrices i through j. One matrix alone costs 0.
  const best = Array.from({ length: count }, () => new Array(count).fill(0));
  for (let span = 2; span <= count; span++) {
    for (let i = 0; i + span - 1 < count; i++) {
      const j = i + span - 1;
      let cheapest = Infinity;
      for (let k = i; k < j; k++) {
        // The last join comes after matrix k. The two sides share the size dims[k + 1].
        const before = best[i][k];
        const after = best[k + 1][j];
        const rows = dims[i];
        const shared = dims[k + 1];
        const cols = dims[j + 1];
        const join = rows * shared * cols;
        const total = before + after + join;
        cheapest = Math.min(cheapest, total);
      }
      best[i][j] = cheapest;
    }
  }
  return best[0][count - 1];
}
