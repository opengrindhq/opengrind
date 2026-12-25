function mstWeight(n, edges) {
  const parent = Array.from({ length: n }, (_, i) => i);
  const find = (x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };
  const byWeight = [...edges].sort((a, b) => a[2] - b[2]);
  let total = 0;
  for (const [u, v, w] of byWeight) {
    const rootU = find(u);
    const rootV = find(v);
    if (rootU !== rootV) {
      parent[rootU] = rootV;
      total += w;
    }
  }
  return total;
}
