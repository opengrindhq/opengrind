function maxBridgesOnPath(n, edges, queries) {
  // Depth-first walk. enter: when each node is reached. low: the earliest node its part can get back to.
  function walk(changed, start) {
    const adj = Array.from({ length: n }, () => []);
    changed.forEach(([u, v], idx) => {
      adj[u].push([v, idx]);
      adj[v].push([u, idx]);
    });
    const enter = new Array(n).fill(-1);
    const low = new Array(n).fill(0);
    const parent = new Array(n).fill(-1);
    const parentEdge = new Array(n).fill(-1);
    const nextEdge = new Array(n).fill(0);
    enter[start] = 0;
    let timer = 1;
    const dfs = [start];
    while (dfs.length > 0) {
      const v = dfs[dfs.length - 1];
      if (nextEdge[v] < adj[v].length) {
        const [to, idx] = adj[v][nextEdge[v]++];
        if (idx === parentEdge[v]) continue;
        if (enter[to] === -1) {
          parent[to] = v;
          parentEdge[to] = idx;
          enter[to] = low[to] = timer++;
          dfs.push(to);
        } else {
          low[v] = Math.min(low[v], enter[to]);
        }
      } else {
        dfs.pop();
        if (parent[v] !== -1) low[parent[v]] = Math.min(low[parent[v]], low[v]);
      }
    }
    return [parent, enter, low];
  }

  const answers = [];
  for (const [A, B, C, D] of queries) {
    const changed = [...edges, [A, B]];
    const [parent, enter, low] = walk(changed, C);
    // Follow the walk back from D to C. Any path from C to D crosses the same bridges.
    const path = [D];
    const kept = [];
    let v = D;
    while (v !== C) {
      const above = parent[v];
      if (low[v] > enter[above]) kept.push([above, v]);
      path.push(above);
      v = above;
    }
    answers.push(kept.length);
  }
  return answers;
}
