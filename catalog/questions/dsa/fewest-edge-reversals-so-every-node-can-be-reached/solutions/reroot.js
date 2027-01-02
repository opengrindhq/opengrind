function minEdgeReversals(n, edges) {
  // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v] of edges) {
    adj[u].push([v, 1]);
    adj[v].push([u, -1]);
  }
  // Walk the tree from node 0 and count the roads that point toward it.
  const parent = new Array(n).fill(-1);
  const delta = new Array(n).fill(0);
  const visited = new Array(n).fill(false);
  const order = [0];
  visited[0] = true;
  let base = 0;
  for (let i = 0; i < order.length; i++) {
    const x = order[i];
    for (const [y, d] of adj[x]) {
      if (!visited[y]) {
        visited[y] = true;
        parent[y] = x;
        delta[y] = d;
        order.push(y);
        if (d === -1) base++;
      }
    }
  }
  // Moving the start across one road changes the count by exactly one.
  const answer = new Array(n).fill(0);
  answer[0] = base;
  for (let i = 1; i < order.length; i++) {
    const child = order[i];
    const p = parent[child];
    answer[child] = answer[p] + delta[child];
  }
  return answer;
}
