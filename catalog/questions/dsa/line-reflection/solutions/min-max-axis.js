function hasReflectionLine(points) {
  const seen = new Set(points.map(([x, y]) => `${x},${y}`));
  let lo = Infinity;
  let hi = -Infinity;
  for (const [x] of points) {
    lo = Math.min(lo, x);
    hi = Math.max(hi, x);
  }
  const total = lo + hi; // a point's x and its mirror's x add up to this; the line stands at total / 2
  for (const [x, y] of points) {
    const mirror = total - x;
    if (!seen.has(`${mirror},${y}`)) return false;
  }
  return true;
}
