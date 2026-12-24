function hasCycle(adj) {
  const n = adj.length;
  // Each edge once: adj lists it from both of its ends.
  const edges = [];
  for (let u = 0; u < n; u++) {
    for (const v of adj[u]) {
      if (u < v) edges.push([u, v]);
    }
  }
  for (const [a, b] of edges) {
    // Search from a without using the edge a-b.
    const seen = new Array(n).fill(false);
    seen[a] = true;
    const found = [a];
    let head = 0;
    while (head < found.length) {
      const u = found[head];
      head++;
      for (const v of adj[u]) {
        // Skip the edge taken out. From b it only leads back to a, which is seen already.
        if (u === a && v === b) continue;
        if (!seen[v]) {
          seen[v] = true;
          found.push(v);
        }
      }
    }
    const joined = seen[b];
    if (joined) return true;
  }
  return false;
}
