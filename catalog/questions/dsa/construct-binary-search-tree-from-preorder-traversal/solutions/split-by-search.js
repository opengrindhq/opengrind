function bstFromPreorder(preorder) {
  // preorder[lo] up to, but not including, preorder[hi] is exactly one subtree.
  function build(lo, hi) {
    if (lo >= hi) {
      return null;
    }
    const root = preorder[lo];
    // Values below the root come first, then values above it: binary search for the first one above.
    let a = lo + 1;
    let b = hi;
    while (a < b) {
      const mid = Math.floor((a + b) / 2);
      if (preorder[mid] > root) {
        b = mid;
      } else {
        a = mid + 1;
      }
    }
    // The right block starts here. When no value is above the root, this is the end of the piece.
    const split = a;
    const node = new TreeNode(root);
    node.left = build(lo + 1, split);
    node.right = build(split, hi);
    return node;
  }

  return build(0, preorder.length);
}
