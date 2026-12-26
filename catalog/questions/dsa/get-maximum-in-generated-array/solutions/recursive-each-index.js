function getMaximumGenerated(n) {
  function value(k) {
    if (k <= 1) return k; // indexes 0 and 1 hold 0 and 1
    const half = Math.floor(k / 2);
    let total;
    if (k % 2 === 0) {
      total = value(half);
    } else {
      const after = half + 1;
      const first = value(half);
      const second = value(after);
      total = first + second;
    }
    return total;
  }

  let best = 0;
  for (let k = 0; k <= n; k++) best = Math.max(best, value(k));
  return best;
}
