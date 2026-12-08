/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function minTrioDegree(n, edges) {
  const adj = Array.from({ length: n + 1 }, () => []);
  const linked = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(false));
  for (const [u, v] of edges) {
    adj[u].push(v);
    adj[v].push(u);
    linked[u][v] = linked[v][u] = true;
  }
  const deg = adj.map((list) => list.length);
  for (const list of adj) list.sort((a, b) => deg[a] - deg[b]);
  let best = -1;
  for (const [u, v] of edges) {
    for (const w of adj[u]) {
      if (linked[v][w]) {
        const d = deg[u] + deg[v] + deg[w] - 6;
        if (best === -1 || d < best) best = d;
        break;
      }
    }
  }
  return best;
}
