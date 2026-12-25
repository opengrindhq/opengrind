function findCenter(edges) {
  const degree = new Map();
  for (const [u, v] of edges) {
    const uCount = (degree.get(u) || 0) + 1;
    const vCount = (degree.get(v) || 0) + 1;
    degree.set(u, uCount);
    degree.set(v, vCount);
  }
  let center = edges[0][0];
  for (const [node, count] of degree) {
    if (count > degree.get(center)) center = node;
  }
  return center;
}
