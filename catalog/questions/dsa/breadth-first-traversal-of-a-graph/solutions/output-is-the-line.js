function breadthFirstOrder(adj) {
  const seen = new Array(adj.length).fill(false);
  seen[0] = true;
  const order = [0];
  for (let i = 0; i < order.length; i++) {
    for (const v of adj[order[i]]) {
      if (!seen[v]) {
        seen[v] = true;
        order.push(v);
      }
    }
  }
  return order;
}
