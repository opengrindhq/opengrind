function hasReflectionLine(points) {
  const seen = new Set(points.map(([x, y]) => `${x},${y}`));
  const firstX = points[0][0];
  for (const [otherX] of points) {
    const total = firstX + otherX; // this line stands at total / 2
    let matched = 0;
    for (const [x, y] of points) {
      const mirror = total - x;
      if (!seen.has(`${mirror},${y}`)) break;
      matched++;
    }
    if (matched === points.length) return true;
  }
  return false;
}
