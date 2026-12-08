function isUnivalTree(root) {
  const target = root.val;
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    if (node.val !== target) return false;
    if (node.left) stack.push(node.left);
    if (node.right) stack.push(node.right);
  }
  return true;
}
