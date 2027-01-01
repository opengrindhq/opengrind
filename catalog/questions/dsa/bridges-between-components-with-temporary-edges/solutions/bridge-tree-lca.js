function maxBridgesOnPath(n, edges, queries) {
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v] of edges) {
    adj[u].push(v);
    adj[v].push(u);
  }
  const tin = new Array(n).fill(-1);
  const low = new Array(n).fill(0);
  const parent = new Array(n).fill(-1);
  const nextEdge = new Array(n).fill(0);
  const isBridge = new Array(n).fill(false);
  const order = [0];
  tin[0] = low[0] = 0;
  let timer = 1;
  const dfs = [0];
  while (dfs.length > 0) {
    const v = dfs[dfs.length - 1];
    if (nextEdge[v] < adj[v].length) {
      const to = adj[v][nextEdge[v]++];
      if (to === parent[v]) continue;
      if (tin[to] === -1) {
        parent[to] = v;
        tin[to] = low[to] = timer++;
        dfs.push(to);
        order.push(to);
      } else {
        low[v] = Math.min(low[v], tin[to]);
      }
    } else {
      dfs.pop();
      if (parent[v] !== -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
    }
  }
  for (const v of order) {
    if (parent[v] !== -1) isBridge[v] = low[v] > tin[parent[v]];
  }
  const comp = new Array(n).fill(0);
  let groups = 0;
  for (const v of order) {
    if (parent[v] === -1 || isBridge[v]) comp[v] = groups++;
    else comp[v] = comp[parent[v]];
  }
  const tree = Array.from({ length: groups }, () => []);
  for (const v of order) {
    if (isBridge[v]) {
      const a = comp[parent[v]];
      const b = comp[v];
      tree[a].push(b);
      tree[b].push(a);
    }
  }
  const depth = new Array(groups).fill(0);
  const up0 = new Array(groups).fill(0);
  const seen = new Array(groups).fill(false);
  const bfs = [0];
  seen[0] = true;
  for (let i = 0; i < bfs.length; i++) {
    const x = bfs[i];
    for (const y of tree[x]) {
      if (!seen[y]) {
        seen[y] = true;
        depth[y] = depth[x] + 1;
        up0[y] = x;
        bfs.push(y);
      }
    }
  }
  let levels = 1;
  while ((1 << levels) <= groups) levels++;
  const up = [up0];
  for (let k = 1; k < levels; k++) {
    const prev = up[k - 1];
    up.push(prev.map((_, x) => prev[prev[x]]));
  }
  function lca(a, b) {
    if (depth[a] < depth[b]) {
      const t = a;
      a = b;
      b = t;
    }
    let diff = depth[a] - depth[b];
    for (let k = 0; diff > 0; k++, diff >>= 1) {
      if (diff & 1) a = up[k][a];
    }
    if (a === b) return a;
    for (let k = levels - 1; k >= 0; k--) {
      if (up[k][a] !== up[k][b]) {
        a = up[k][a];
        b = up[k][b];
      }
    }
    return up[0][a];
  }
  function dist(a, b) {
    return depth[a] + depth[b] - 2 * depth[lca(a, b)];
  }
  return queries.map(([A, B, C, D]) => {
    const a = comp[A];
    const b = comp[B];
    const c = comp[C];
    const d = comp[D];
    const ab = dist(a, b);
    const cd = dist(c, d);
    const ac = dist(a, c);
    const bd = dist(b, d);
    const ad = dist(a, d);
    const bc = dist(b, c);
    // Bridges on the path from C to D that also lie on the path from A to B stop being bridges.
    // Pair the four ends the other way: each shared bridge is in ab + cd twice, and in the shorter pairing not at all.
    const both = ab + cd;
    const straight = ac + bd;
    const crossed = ad + bc;
    const shorter = Math.min(straight, crossed);
    const saved = both - shorter;
    const overlap = Math.max(0, saved) / 2;
    return cd - overlap;
  });
}
