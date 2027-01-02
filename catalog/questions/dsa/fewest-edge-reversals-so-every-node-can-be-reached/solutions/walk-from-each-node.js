function minEdgeReversals(n, edges) {
  // Each road is stored at both ends: +1 when walking along it, -1 when walking against it.
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v] of edges) {
    adj[u].push([v, 1]);
    adj[v].push([u, -1]);
  }
  const answer = new Array(n).fill(0);
  for (let start = 0; start < n; start++) {
    // Walk out from this start, whatever the arrows say, and list the roads that point back at us.
    const toTurn = [];
    const visited = new Array(n).fill(false);
    visited[start] = true;
    const pending = [start];
    while (pending.length > 0) {
      const x = pending.pop();
      for (const [y, d] of adj[x]) {
        if (!visited[y]) {
          visited[y] = true;
          pending.push(y);
          if (d === -1) toTurn.push([y, x]);
        }
      }
    }
    answer[start] = toTurn.length;
  }
  return answer;
}
