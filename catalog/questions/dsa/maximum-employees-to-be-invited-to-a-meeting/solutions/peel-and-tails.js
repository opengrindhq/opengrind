function maximumInvitations(favorite) {
  const n = favorite.length;
  const indeg = new Array(n).fill(0);
  const depth = new Array(n).fill(0);
  for (const f of favorite) indeg[f]++;

  const queue = [];
  for (let i = 0; i < n; i++) {
    if (indeg[i] === 0) queue.push(i);
  }
  for (let head = 0; head < queue.length; head++) {
    const u = queue[head];
    const v = favorite[u];
    depth[v] = Math.max(depth[v], depth[u] + 1);
    if (--indeg[v] === 0) queue.push(v);
  }

  const visited = new Array(n).fill(false);
  let bestRing = 0;
  let pairTotal = 0;
  for (let i = 0; i < n; i++) {
    if (indeg[i] === 0 || visited[i]) continue;
    const ring = [];
    let j = i;
    while (!visited[j]) {
      visited[j] = true;
      ring.push(j);
      j = favorite[j];
    }
    if (ring.length === 2) pairTotal += 2 + depth[ring[0]] + depth[ring[1]];
    else bestRing = Math.max(bestRing, ring.length);
  }
  return Math.max(bestRing, pairTotal);
}
