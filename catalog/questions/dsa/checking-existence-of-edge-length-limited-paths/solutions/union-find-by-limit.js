/**
 * @param {number} n
 * @param {number[][]} edgeList
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function distanceLimitedPathsExist(n, edgeList, queries) {
  const parent = Array.from({ length: n }, (_, i) => i);
  const root = (x) => {
    while (parent[x] !== x) {
      parent[x] = parent[parent[x]];
      x = parent[x];
    }
    return x;
  };
  const edges = [...edgeList].sort((a, b) => a[2] - b[2]);
  // Query numbers, smallest limit first. The numbers say where each answer belongs.
  const order = queries.map((_, i) => i).sort((x, y) => queries[x][2] - queries[y][2]);
  const answer = new Array(queries.length).fill(false);
  let k = 0;
  for (const qi of order) {
    const [p, q, limit] = queries[qi];
    // Edges joined for smaller limits stay joined, so k never moves back.
    while (k < edges.length && edges[k][2] < limit) {
      const [u, v] = edges[k];
      const rootU = root(u), rootV = root(v);
      parent[rootU] = rootV;
      k++;
    }
    const rootP = root(p), rootQ = root(q);
    answer[qi] = rootP === rootQ;
  }
  return answer;
}
