function maxPoints(points) {
  const n = points[0].length;
  let best = points[0].slice(); // best[k]: the highest score of a path that ends at column k
  for (let r = 1; r < points.length; r++) {
    const nextBest = new Array(n);
    for (let c = 0; c < n; c++) {
      let carried = best[c];
      for (let k = 0; k < n; k++) {
        // What the score above column k is worth once it has moved to column c.
        const arriving = best[k] - Math.abs(c - k);
        carried = Math.max(carried, arriving);
      }
      nextBest[c] = points[r][c] + carried;
    }
    best = nextBest;
  }
  return Math.max(...best);
}
