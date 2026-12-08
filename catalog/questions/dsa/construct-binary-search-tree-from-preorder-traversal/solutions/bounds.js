function bstFromPreorder(preorder) {
  let pos = 0;

  function build(low, high) {
    if (pos === preorder.length || preorder[pos] <= low || preorder[pos] >= high) {
      return null;
    }
    const value = preorder[pos++];
    const node = new TreeNode(value);
    node.left = build(low, value);
    node.right = build(value, high);
    return node;
  }

  return build(-Infinity, Infinity);
}
