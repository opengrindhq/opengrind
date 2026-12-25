function findCenter(edges) {
  const n = edges.length + 1;
  const needed = n - 1; // one edge to every other node
  for (let node = 1; node <= n; node++) {
    let touching = 0;
    for (const [u, v] of edges) {
      if (u === node || v === node) touching++;
    }
    if (touching === needed) return node;
  }
  return -1;
}
