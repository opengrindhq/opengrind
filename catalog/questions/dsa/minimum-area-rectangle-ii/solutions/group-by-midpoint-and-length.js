function minAreaFreeRect(points) {
  // Each pair of points is a possible diagonal, stored under its coordinate sums and squared length.
  const groups = new Map();
  let best = -1;
  for (let i = 0; i < points.length; i++) {
    for (let j = i + 1; j < points.length; j++) {
      const p = points[i], q = points[j];
      const dx = q[0] - p[0], dy = q[1] - p[1];
      const sumX = p[0] + q[0], sumY = p[1] + q[1];
      const length2 = dx * dx + dy * dy;
      const key = `${sumX},${sumY},${length2}`;
      const group = groups.get(key) || [];
      for (const [ex, ey] of group) {
        // Two diagonals in one group form a rectangle; its area is half their cross product.
        const area = Math.abs(dx * ey - dy * ex) / 2;
        if (best < 0 || area < best) best = area;
      }
      group.push([dx, dy]);
      groups.set(key, group);
    }
  }
  return best < 0 ? 0 : best;
}
