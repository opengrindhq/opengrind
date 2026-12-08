function isCousins(root, x, y) {
  // Value -> [depth, parent's value]. The root's parent is -1, which no node holds.
  const found = new Map();
  function walk(node, parent, depth) {
    if (!node) {
      return;
    }
    if (node.val === x || node.val === y) {
      found.set(node.val, [depth, parent]);
    }
    walk(node.left, node.val, depth + 1);
    walk(node.right, node.val, depth + 1);
  }
  walk(root, -1, 0);
  const [depthX, parentX] = found.get(x);
  const [depthY, parentY] = found.get(y);
  return depthX === depthY && parentX !== parentY;
}
