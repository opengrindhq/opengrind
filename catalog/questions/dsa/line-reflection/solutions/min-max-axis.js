function hasReflectionLine(points) {
  const seen = new Set(points.map(([x, y]) => `${x},${y}`));
  let lo = Infinity;
  let hi = -Infinity;
  for (const [x] of points) {
    lo = Math.min(lo, x);
    hi = Math.max(hi, x);
  }
  // The line sits at (lo + hi) / 2, so a point at x mirrors to lo + hi - x.
  const total = lo + hi;
  return points.every(([x, y]) => seen.has(`${total - x},${y}`));
}
