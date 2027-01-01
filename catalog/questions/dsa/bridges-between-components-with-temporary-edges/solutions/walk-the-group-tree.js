function maxBridgesOnPath(n, edges, queries) {
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v] of edges) {
    adj[u].push(v);
    adj[v].push(u);
  }

  // Depth-first walk from node 0. enter: when each node is reached. low: the earliest node its part can get back to.
  const enter = new Array(n).fill(-1);
  const low = new Array(n).fill(0);
  const parent = new Array(n).fill(-1);
  const nextEdge = new Array(n).fill(0);
  const order = [0];
  enter[0] = 0;
  const dfs = [0];
  while (dfs.length > 0) {
    const v = dfs[dfs.length - 1];
    if (nextEdge[v] < adj[v].length) {
      const to = adj[v][nextEdge[v]++];
      if (to === parent[v]) continue;
      if (enter[to] === -1) {
        parent[to] = v;
        enter[to] = low[to] = order.length;
        dfs.push(to);
        order.push(to);
      } else {
        low[v] = Math.min(low[v], enter[to]);
      }
    } else {
      dfs.pop();
      if (parent[v] !== -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
    }
  }

  // A node entered by a bridge starts a new group. Any other node joins the group of the node above it.
  // A group is named by its first node. up: the group above it. depth: how many bridges lie between it and the root.
  const group = new Array(n).fill(-1);
  group[0] = 0;
  const up = new Array(n).fill(0);
  const depth = new Array(n).fill(0);
  for (const v of order.slice(1)) {
    const above = parent[v];
    if (low[v] > enter[above]) {
      group[v] = v;
      up[v] = group[above];
      depth[v] = depth[up[v]] + 1;
    } else {
      group[v] = group[above];
    }
  }

  // The bridges between groups x and y, each as its lower and upper group.
  function climb(x, y) {
    const route = [];
    while (x !== y) {
      if (depth[x] < depth[y]) [x, y] = [y, x];
      route.push([x, up[x]]);
      x = up[x];
    }
    return route;
  }

  const closedBy = new Array(n).fill(-1);
  const answers = [];
  queries.forEach(([A, B, C, D], i) => {
    const closed = climb(group[A], group[B]);
    for (const [lower] of closed) closedBy[lower] = i;
    const route = climb(group[C], group[D]);
    const kept = route.filter(([lower]) => closedBy[lower] !== i);
    answers.push(kept.length);
  });
  return answers;
}
