function topologicalOrder(adj) {
  const n = adj.length;
  const unplaced = Array.from({ length: n }, (_, u) => u);
  const order = [];
  while (unplaced.length > 0) {
    const pointedAt = new Array(n).fill(false); // does an unplaced node point to this one?
    for (const u of unplaced) for (const v of adj[u]) pointedAt[v] = true;
    const held = unplaced.filter((u) => pointedAt[u]);
    const free = unplaced.filter((u) => !pointedAt[u]);
    const node = free[0]; // with no cycles, some node is always free
    order.push(node);
    unplaced.splice(unplaced.indexOf(node), 1);
  }
  return order;
}
