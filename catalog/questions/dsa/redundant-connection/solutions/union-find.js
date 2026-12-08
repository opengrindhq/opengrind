function findRedundantConnection(edges) {
  const n = edges.length;
  const parent = Array.from({ length: n + 1 }, (_, i) => i);
  const findRoot = (node) => {
    while (parent[node] !== node) {
      parent[node] = parent[parent[node]]; // halve the path as we go
      node = parent[node];
    }
    return node;
  };
  for (const [a, b] of edges) {
    const rootA = findRoot(a);
    const rootB = findRoot(b);
    if (rootA === rootB) {
      return [a, b];
    }
    parent[rootA] = rootB;
  }
  return [];
}
