function segregateOddEvenNodes(head) {
  const oddNodes = [], evenNodes = [];
  let node = head;
  while (node) {
    // Not "=== 1": a negative odd value has a remainder of -1 here.
    if (node.val % 2 !== 0) {
      oddNodes.push(node);
    } else {
      evenNodes.push(node);
    }
    node = node.next;
  }

  const nodes = oddNodes.concat(evenNodes);
  if (nodes.length === 0) {
    return null;
  }
  for (let i = 0; i + 1 < nodes.length; i++) {
    nodes[i].next = nodes[i + 1];
  }
  nodes[nodes.length - 1].next = null;
  return nodes[0];
}
