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
  const order = queries.map((_, i) => i).sort((x, y) => queries[x][2] - queries[y][2]);
  const answer = new Array(queries.length).fill(false);
  let k = 0;
  for (const qi of order) {
    const [p, q, limit] = queries[qi];
    while (k < edges.length && edges[k][2] < limit) {
      const a = root(edges[k][0]);
      parent[a] = root(edges[k][1]);
      k++;
    }
    answer[qi] = root(p) === root(q);
  }
  return answer;
}
