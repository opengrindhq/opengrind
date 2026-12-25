function findCenter(edges) {
  const [a, b] = edges[0];
  const [c, d] = edges[1];
  const center = a === c || a === d ? a : b;
  return center;
}
