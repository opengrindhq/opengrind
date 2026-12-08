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
  const up = [parent.slice()];
  for (let j = 1; j < log; j++) {
    const prev = up[j - 1];
    up.push(prev.map((_, v) => prev[prev[v]]));
  }

  const lca = (a, b) => {
    if (depth[a] < depth[b]) [a, b] = [b, a];
    let diff = depth[a] - depth[b];
    for (let j = 0; diff > 0; j++, diff >>= 1) {
      if (diff & 1) a = up[j][a];
    }
    if (a === b) return a;
    for (let j = log - 1; j >= 0; j--) {
      if (up[j][a] !== up[j][b]) {
        a = up[j][a];
        b = up[j][b];
      }
    }
    return up[0][a];
  };

  return queries.map(([a, b]) => {
    const top = lca(a, b);
    const length = depth[a] + depth[b] - 2 * depth[top];
    let best = 0;
    for (let w = 1; w <= 26; w++) {
      best = Math.max(best, cnt[a][w] + cnt[b][w] - 2 * cnt[top][w]);
    }
    return length - best;
  });
}
