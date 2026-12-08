function flatten(root) {
  let node = root;
  while (node) {
    if (node.left) {
      let rightmost = node.left;
      while (rightmost.right) rightmost = rightmost.right;
      rightmost.right = node.right;
      node.right = node.left;
      node.left = null;
    }
    node = node.right;
  }
}
