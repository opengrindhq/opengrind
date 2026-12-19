function reorderList(head) {
  const nodes = [];
  let node = head;
  while (node) {
    nodes.push(node);
    node = node.next;
  }
  let i = 0, j = nodes.length - 1;
  while (i < j) {
    nodes[i].next = nodes[j];
    i += 1;
    if (i === j) {
      break;
    }
    nodes[j].next = nodes[i];
    j -= 1;
  }
  nodes[i].next = null;
}
