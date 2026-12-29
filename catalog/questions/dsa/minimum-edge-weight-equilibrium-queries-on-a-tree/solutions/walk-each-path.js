function minOperationsQueries(n, edges, queries) {
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v, w] of edges) {
    adj[u].push([v, w]);
    adj[v].push([u, w]);
  }
  const depth = new Array(n).fill(0);
  const parent = new Array(n).fill(0);
  const weight = new Array(n).fill(0); // weight[v] is the weight of the edge from v up to its parent
  const seen = new Array(n).fill(false);
  seen[0] = true;
  const order = [0];
  for (let i = 0; i < order.length; i++) {
    const v = order[i];
    for (const [u, w] of adj[v]) {
      if (seen[u]) continue;
      seen[u] = true;
      parent[u] = v;
      weight[u] = w;
      depth[u] = depth[v] + 1;
      order.push(u);
    }
  }

  return queries.map(([a, b]) => {
    let x = a;
    let y = b;
    const path = []; // the lower end of each edge passed
    const counts = new Array(27).fill(0);
    let kept = 0; // the most common weight so far
    let changes = 0;
    while (x !== y) {
      let node;
      if (depth[x] >= depth[y]) {
        node = x;
        x = parent[x];
      } else {
        node = y;
        y = parent[y];
      }
      path.push(node);
      const w = weight[node];
      counts[w]++;
      if (counts[w] > counts[kept]) kept = w;
      changes = path.length - counts[kept];
    }
    return changes;
  });
}
