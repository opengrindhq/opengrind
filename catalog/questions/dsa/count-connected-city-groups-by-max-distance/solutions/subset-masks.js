function countConnectedGroups(n, edges) {
  const adj = Array.from({ length: n + 1 }, () => []);
  for (const [u, v] of edges) {
    adj[u].push(v);
    adj[v].push(u);
  }
  // dist[a][b] is the number of roads between cities a and b. Row 0 and column 0 are unused.
  const dist = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(-1));
  for (let start = 1; start <= n; start++) {
    dist[start][start] = 0;
    const queue = [start];
    for (let head = 0; head < queue.length; head++) {
      const x = queue[head];
      for (const y of adj[x]) {
        if (dist[start][y] < 0) {
          dist[start][y] = dist[start][x] + 1;
          queue.push(y);
        }
      }
    }
  }
  const answer = new Array(n - 1).fill(0);
  for (let mask = 1; mask < (1 << n); mask++) {
    // Bit city - 1 of mask is set when the city is in the group.
    const group = [];
    for (let city = 1; city <= n; city++) {
      if ((mask >> (city - 1)) & 1) group.push(city);
    }
    const size = group.length;
    if (size < 2) continue;
    let inside = 0;
    for (const [u, v] of edges) {
      if (((mask >> (u - 1)) & 1) && ((mask >> (v - 1)) & 1)) inside++;
    }
    // The roads form no loop, so each road inside the group joins two of its pieces.
    const pieces = size - inside;
    if (pieces !== 1) continue;
    let spread = 0;
    for (const a of group) {
      for (const b of group) spread = Math.max(spread, dist[a][b]);
    }
    answer[spread - 1]++;
  }
  return answer;
}
