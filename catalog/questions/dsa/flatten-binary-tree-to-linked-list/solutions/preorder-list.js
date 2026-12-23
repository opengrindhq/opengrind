function flatten(root) {
  const nodes = [];
  const stack = root ? [root] : [];
  while (stack.length > 0) {
    const node = stack.pop();
    nodes.push(node);
    if (node.right) stack.push(node.right);
    if (node.left) stack.push(node.left);
  }
  for (let i = 0; i + 1 < nodes.length; i++) {
    const current = nodes[i];
    const following = nodes[i + 1];
    current.left = null;
    current.right = following;
  }
  if (nodes.length > 0) {
    const last = nodes[nodes.length - 1];
    last.left = null;
    last.right = null;
  }
}
