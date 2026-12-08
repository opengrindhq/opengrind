function minAreaFreeRect(points) {
  // Each pair of points is a candidate diagonal, grouped by its midpoint sum and squared length.
  const groups = new Map();
  let best = -1;
  for (let i = 0; i < points.length; i++) {
    for (let j = i + 1; j < points.length; j++) {
      const [x1, y1] = points[i];
      const [x2, y2] = points[j];
      const key = `${x1 + x2},${y1 + y2},${(x1 - x2) ** 2 + (y1 - y2) ** 2}`;
      const group = groups.get(key) || [];
      for (const [dx, dy] of group) {
        // Two diagonals in one group form a rectangle; its area is half their cross product.
        const area = Math.abs((x2 - x1) * dy - (y2 - y1) * dx) / 2;
        if (best < 0 || area < best) best = area;
      }
      group.push([x2 - x1, y2 - y1]);
      groups.set(key, group);
    }
  }
  return best < 0 ? 0 : best;
}
