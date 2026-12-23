function bstFromPreorder(preorder) {
  function insert(node, value) {
    if (node === null) {
      return new TreeNode(value);
    }
    if (value < node.val) {
      node.left = insert(node.left, value);
    } else {
      node.right = insert(node.right, value);
    }
    return node;
  }

  let root = null;
  for (const value of preorder) {
    root = insert(root, value);
  }
  return root;
}
