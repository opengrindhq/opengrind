function bstFromPreorder(preorder) {
  let pos = 0;

  function build(low, high) {
    // The next value joins this subtree only if it lies strictly between the limits.
    if (pos === preorder.length || preorder[pos] <= low || preorder[pos] >= high) {
      return null;
    }
    const value = preorder[pos];
    pos++;
    const node = new TreeNode(value);
    node.left = build(low, value);
    node.right = build(value, high);
    return node;
  }

  return build(-Infinity, Infinity);
}
