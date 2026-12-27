function sufficientSubset(root, limit) {
  if (root == null) return null;
  // Each node with the total of its path from the root. A parent is always listed before its children.
  const order = [];
  const stack = [[root, root.val]];
  while (stack.length > 0) {
    const [node, total] = stack.pop();
    order.push([node, total]);
    if (node.left != null) stack.push([node.left, total + node.left.val]);
    if (node.right != null) stack.push([node.right, total + node.right.val]);
  }
  const alive = new Map();
  for (let i = order.length - 1; i >= 0; i--) {
    const [node, total] = order[i];
    let keep;
    if (node.left == null && node.right == null) {
      keep = total >= limit;
    } else {
      if (node.left != null && !alive.get(node.left)) node.left = null;
      if (node.right != null && !alive.get(node.right)) node.right = null;
      keep = node.left != null || node.right != null;
    }
    alive.set(node, keep);
  }
  return alive.get(root) ? root : null;
}
