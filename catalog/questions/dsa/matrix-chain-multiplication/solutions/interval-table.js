function minMultiplications(dims) {
  const count = dims.length - 1;
  const best = Array.from({ length: count }, () => new Array(count).fill(0));
  for (let span = 2; span <= count; span++) {
    for (let i = 0; i + span - 1 < count; i++) {
      const j = i + span - 1;
      let here = Infinity;
      for (let k = i; k < j; k++) {
        const cost = best[i][k] + best[k + 1][j] + dims[i] * dims[k + 1] * dims[j + 1];
        here = Math.min(here, cost);
      }
      best[i][j] = here;
    }
  }
  return best[0][count - 1];
}
