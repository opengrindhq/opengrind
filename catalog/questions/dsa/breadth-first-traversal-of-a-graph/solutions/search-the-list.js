function breadthFirstOrder(adj) {
  const order = [0];
  for (let i = 0; i < order.length; i++) {
    const u = order[i];
    for (const v of adj[u]) {
      if (!order.includes(v)) {
        order.push(v);
      }
    }
  }
  return order;
}
