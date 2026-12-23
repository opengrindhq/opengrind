function walk(node, order) {
  if (node == null) return;
  walk(node.left, order);
  order.push(node);
  walk(node.right, order);
}

function inorderSuccessor(root, p) {
  const nodes = [];
  walk(root, nodes);
  for (let i = 0; i < nodes.length; i++) {
    if (nodes[i].val === p.val) {
      return i + 1 < nodes.length ? nodes[i + 1] : null;
    }
  }
  return null;
}
