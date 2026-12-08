function numPoints(darts, r) {
  const n = darts.length;
  let best = 1;
  const r2 = r * r;
  for (let i = 0; i < n; i++) {
    const xi = darts[i][0], yi = darts[i][1];
    for (let j = i + 1; j < n; j++) {
      const xj = darts[j][0], yj = darts[j][1];
      const dx = xj - xi, dy = yj - yi;
      const d2 = dx * dx + dy * dy;
      if (d2 > 4 * r2) continue;
      const h = Math.sqrt(r2 - d2 / 4);
      const d = Math.sqrt(d2);
      const mx = (xi + xj) / 2, my = (yi + yj) / 2;
      const ox = -dy / d * h, oy = dx / d * h;
      for (const [cx, cy] of [[mx + ox, my + oy], [mx - ox, my - oy]]) {
        let count = 0;
        for (const [x, y] of darts) {
          if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 + 1e-6) count++;
        }
        if (count > best) best = count;
      }
    }
  }
  return best;
}
