function oddEvenList(head) {
  const nodes = [];
  for (let node = head; node; node = node.next) nodes.push(node);
  const order = [];
  for (let i = 0; i < nodes.length; i += 2) order.push(nodes[i]);
  for (let i = 1; i < nodes.length; i += 2) order.push(nodes[i]);
  for (let i = 0; i + 1 < order.length; i++) {
    const a = order[i], b = order[i + 1];
    a.next = b;
  }
  if (order.length === 0) return null;
  order[order.length - 1].next = null;
  return order[0];
}
