function findRedundantConnection(edges) {
  const n = edges.length;
  for (let skip = n - 1; skip >= 0; skip--) {
    // Build the graph without this edge, then check that every node is still reachable from node 1.
    const adjacency = Array.from({ length: n + 1 }, () => []);
    for (let index = 0; index < n; index++) {
      if (index !== skip) {
        const [a, b] = edges[index];
        adjacency[a].push(b);
        adjacency[b].push(a);
      }
    }
    const seen = new Set([1]);
    const stack = [1];
    while (stack.length > 0) {
      const node = stack.pop();
      for (const nxt of adjacency[node]) {
        if (!seen.has(nxt)) {
          seen.add(nxt);
          stack.push(nxt);
        }
      }
    }
    if (seen.size === n) {
      return edges[skip];
    }
  }
  return [];
}
