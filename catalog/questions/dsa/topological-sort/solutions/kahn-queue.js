function topologicalOrder(adj) {
  const n = adj.length;
  const inCount = new Array(n).fill(0);
  for (const targets of adj) for (const v of targets) inCount[v]++;
  const order = []; // the part from head on is the queue of free nodes
  for (let u = 0; u < n; u++) if (inCount[u] === 0) order.push(u);
  for (let head = 0; head < order.length; head++) {
    const u = order[head];
    for (const v of adj[u]) if (--inCount[v] === 0) order.push(v);
  }
  return order;
}
