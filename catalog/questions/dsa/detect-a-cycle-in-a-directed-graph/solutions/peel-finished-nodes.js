function hasCycle(adj) {
  const n = adj.length;
  const inCount = new Array(n).fill(0);
  for (const targets of adj) for (const v of targets) inCount[v]++;
  const queue = [];
  for (let u = 0; u < n; u++) if (inCount[u] === 0) queue.push(u);
  for (let head = 0; head < queue.length; head++) {
    const u = queue[head];
    for (const v of adj[u]) if (--inCount[v] === 0) queue.push(v);
  }
  return queue.length < n;
}
