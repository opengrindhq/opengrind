/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function minTrioDegree(n, edges) {
  const byDegree = Array.from({ length: n + 1 }, () => []);
  const linked = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(false));
  for (const [x, y] of edges) {
    byDegree[x].push(y);
    byDegree[y].push(x);
    linked[x][y] = linked[y][x] = true;
  }
  const deg = byDegree.map((list) => list.length);
  // Neighbors sorted by degree: the first one that also touches the other end is the cheapest third node.
  for (const list of byDegree) list.sort((a, b) => deg[a] - deg[b]);
  let best = -1;
  for (const [u, v] of edges) {
    let third = 0; // nodes start at 1, so 0 means no third node yet
    for (const w of byDegree[u]) {
      if (linked[v][w]) {
        third = w;
        break;
      }
    }
    if (third !== 0) {
      const total = deg[u] + deg[v] + deg[third];
      // The three edges inside the trio are each in the total twice.
      const d = total - 6;
      if (best === -1 || d < best) best = d;
    }
  }
  return best;
}
