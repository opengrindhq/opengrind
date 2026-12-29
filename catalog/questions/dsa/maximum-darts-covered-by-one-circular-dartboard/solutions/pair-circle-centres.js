function numPoints(darts, r) {
  const r2 = r * r;
  const widest = 4 * r2; // the width of the board, squared

  function covered(cx, cy) {
    let count = 0;
    for (const [x, y] of darts) {
      // The small allowance keeps a dart on the edge from being lost to rounding.
      if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 + 1e-6) count++;
    }
    return count;
  }

  const n = darts.length;
  let best = 1;
  for (let i = 0; i < n - 1; i++) {
    const [xi, yi] = darts[i];
    for (let j = i + 1; j < n; j++) {
      const [xj, yj] = darts[j];
      const dx = xj - xi, dy = yj - yi;
      const d2 = dx * dx + dy * dy;
      if (d2 > widest) continue;
      // Both centres lie on the line through the midpoint, square to the pair, at distance h from it.
      const h = Math.sqrt(r2 - d2 / 4);
      const d = Math.sqrt(d2);
      const mx = (xi + xj) / 2, my = (yi + yj) / 2;
      const ox = -dy / d * h, oy = dx / d * h;
      const first = covered(mx + ox, my + oy);
      const second = covered(mx - ox, my - oy);
      best = Math.max(best, first, second);
    }
  }
  return best;
}
