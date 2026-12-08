function countPoints(points, queries) {
  return queries.map(([cx, cy, r]) => {
    let inside = 0;
    for (const [x, y] of points) {
      if ((x - cx) ** 2 + (y - cy) ** 2 <= r * r) inside++;
    }
    return inside;
  });
}
