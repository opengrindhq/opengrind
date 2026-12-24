function findMaxValueOfEquation(points, k) {
  let best = null;
  const n = points.length;
  for (let i = 0; i < n; i++) {
    const [xi, yi] = points[i];
    for (let j = i + 1; j < n; j++) {
      const [xj, yj] = points[j];
      const gap = xj - xi;
      if (gap > k) break; // x only grows, so every later point is too far as well
      const value = yi + yj + gap;
      if (best === null || value > best) best = value;
    }
  }
  return best;
}
