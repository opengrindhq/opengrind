function oddEvenList(head) {
  let count = 0;
  for (let node = head; node; node = node.next) count++;
  const order = [];
  for (let index = 0; index < count; index += 2) order.push(index);
  for (let index = 1; index < count; index += 2) order.push(index);
  const nodes = [];
  for (const index of order) {
    let node = head;
    for (let step = 0; step < index; step++) node = node.next;
    nodes.push(node);
  }
  for (let i = 0; i + 1 < nodes.length; i++) nodes[i].next = nodes[i + 1];
  if (nodes.length === 0) return null;
  nodes[nodes.length - 1].next = null;
  return nodes[0];
}
