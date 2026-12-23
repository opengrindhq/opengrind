function minMultiplications(dims) {
  // Cheapest way to multiply matrices i through j, counted from 0.
  function cost(i, j) {
    if (i === j) return 0;
    let cheapest = Infinity;
    for (let k = i; k < j; k++) {
      // The last join comes after matrix k. The two sides share the size dims[k + 1].
      const before = cost(i, k);
      const after = cost(k + 1, j);
      const rows = dims[i];
      const shared = dims[k + 1];
      const cols = dims[j + 1];
      const join = rows * shared * cols;
      const total = before + after + join;
      cheapest = Math.min(cheapest, total);
    }
    return cheapest;
  }
  const least = cost(0, dims.length - 2);
  return least;
}
