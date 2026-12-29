/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function minTrioDegree(n, edges) {
  const linked = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(false));
  const deg = new Array(n + 1).fill(0);
  for (const [u, v] of edges) {
    linked[u][v] = linked[v][u] = true;
    deg[u]++;
    deg[v]++;
  }
  let best = -1;
  // a < b < c, so each set of three nodes is met once.
  for (let a = 1; a <= n - 2; a++) {
    for (let b = a + 1; b <= n - 1; b++) {
      if (!linked[a][b]) continue;
      for (let c = b + 1; c <= n; c++) {
        const joined = linked[a][c] && linked[b][c];
        if (joined) {
          const total = deg[a] + deg[b] + deg[c];
          // The three edges inside the trio are each in the total twice.
          const d = total - 6;
          if (best === -1 || d < best) best = d;
        }
      }
    }
  }
  return best;
}
