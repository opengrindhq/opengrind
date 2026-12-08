function topologicalOrder(adj) {
  const n = adj.length;
  const inCount = new Array(n).fill(0);
  for (const targets of adj) for (const v of targets) inCount[v]++;
  const order = [];
  for (let u = 0; u < n; u++) if (inCount[u] === 0) order.push(u);
  for (let head = 0; head < order.length; head++) {
    for (const v of adj[order[head]]) if (--inCount[v] === 0) order.push(v);
  }
  return order;
}
