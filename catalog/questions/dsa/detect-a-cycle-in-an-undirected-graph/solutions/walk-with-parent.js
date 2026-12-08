function hasCycle(adj) {
  const n = adj.length;
  const seen = new Array(n).fill(false);
  const parent = new Array(n).fill(-1);
  for (let start = 0; start < n; start++) {
    if (seen[start]) continue;
    seen[start] = true;
    const stack = [start];
    while (stack.length > 0) {
      const u = stack.pop();
      for (const v of adj[u]) {
        if (!seen[v]) {
          seen[v] = true;
          parent[v] = u;
          stack.push(v);
        } else if (v !== parent[u]) {
          return true;
        }
      }
    }
  }
  return false;
}
