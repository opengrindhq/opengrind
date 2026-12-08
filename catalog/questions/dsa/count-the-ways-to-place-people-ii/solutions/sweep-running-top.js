function numberOfPairs(points) {
  const pts = points
    .map((p) => [p[0], p[1]])
    .sort((p, q) => (p[0] !== q[0] ? p[0] - q[0] : q[1] - p[1]));
  const n = pts.length;
  let count = 0;
  for (let i = 0; i < n; i++) {
    const ay = pts[i][1];
    let top = -Infinity;
    for (let j = i + 1; j < n; j++) {
      const by = pts[j][1];
      if (by > ay) continue;
      if (by > top) {
        count++;
        top = by;
      }
    }
  }
  return count;
}
