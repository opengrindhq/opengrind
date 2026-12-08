function countConnectedGroups(n, edges) {
  const adj = Array.from({ length: n }, () => []);
  for (const [u, v] of edges) {
    adj[u - 1].push(v - 1);
    adj[v - 1].push(u - 1);
  }
  // dist[a][b] is the number of roads between cities a and b.
  const dist = [];
  for (let s = 0; s < n; s++) {
    const d = new Array(n).fill(-1);
    d[s] = 0;
    const queue = [s];
    for (let head = 0; head < queue.length; head++) {
      const x = queue[head];
      for (const y of adj[x]) {
        if (d[y] < 0) {
          d[y] = d[x] + 1;
          queue.push(y);
        }
      }
    }
    dist.push(d);
  }
  const answer = new Array(n - 1).fill(0);
  for (let mask = 1; mask < (1 << n); mask++) {
    const members = [];
    for (let i = 0; i < n; i++) {
      if ((mask >> i) & 1) members.push(i);
    }
    if (members.length < 2) continue;
    // A group of cities is connected in a tree exactly when it keeps size - 1 roads.
    let inside = 0;
    for (const [u, v] of edges) {
      if (((mask >> (u - 1)) & 1) && ((mask >> (v - 1)) & 1)) inside++;
    }
    if (inside !== members.length - 1) continue;
    let spread = 0;
    for (const a of members) {
      for (const b of members) spread = Math.max(spread, dist[a][b]);
    }
    answer[spread - 1]++;
  }
  return answer;
}
