function inorderSuccessor(root, p) {
  let candidate = null;
  let node = root;
  while (node != null) {
    if (node.val > p.val) {
      candidate = node;
      node = node.left;
    } else {
      node = node.right;
    }
  }
  return candidate;
}
