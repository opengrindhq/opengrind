function minOperationsQueries(n, edges, queries) {
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v, w] of edges) {
    adj[u].push([v, w]);
    adj[v].push([u, w]);
  }
  let log = 1;
  while (1 << log < n) log++;
  const depth = new Array(n).fill(0);
  const parent = new Array(n).fill(0);
  // cnt[v][w] is how many edges of weight w lie between the root and v.
  const cnt = new Array(n);
  cnt[0] = new Array(27).fill(0);
  const seen = new Array(n).fill(false);
  seen[0] = true;
  const order = [0];
  for (let i = 0; i < order.length; i++) {
    const v = order[i];
    for (const [u, w] of adj[v]) {
      if (seen[u]) continue;
      seen[u] = true;
      parent[u] = v;
      depth[u] = depth[v] + 1;
      cnt[u] = cnt[v].slice();
      cnt[u][w]++;
      order.push(u);
    }
  }
  // up[j][v] is the node 2^j edges above v. A jump past the root stays on the root.
  const up = [parent.slice()];
  for (let j = 1; j < log; j++) {
    const prev = up[j - 1];
    up.push(prev.map((_, v) => prev[prev[v]]));
  }

  const lca = (x, y) => {
    if (depth[x] < depth[y]) [x, y] = [y, x];
    let gap = depth[x] - depth[y];
    for (let j = 0; gap > 0; j++, gap >>= 1) {
      if (gap & 1) x = up[j][x];
    }
    if (x === y) return x;
    for (let j = log - 1; j >= 0; j--) {
      const toX = up[j][x];
      const toY = up[j][y];
      if (toX !== toY) {
        x = toX;
        y = toY;
      }
    }
    return parent[x];
  };

  return queries.map(([a, b]) => {
    const top = lca(a, b);
    const length = depth[a] + depth[b] - 2 * depth[top];
    let best = 0;
    for (let w = 1; w <= 26; w++) {
      // The edges above the top node are in both cnt[a] and cnt[b], so cnt[top] is taken away twice.
      const onPath = cnt[a][w] + cnt[b][w] - 2 * cnt[top][w];
      best = Math.max(best, onPath);
    }
    const changes = length - best;
    return changes;
  });
}
