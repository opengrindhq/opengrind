function countUnivalueSubtrees(root) {
  // True when every node from here down holds this value. Stops at the first that doesn't.
  function sameAs(node, value) {
    if (node == null) return true;
    return node.val === value && sameAs(node.left, value) && sameAs(node.right, value);
  }

  function count(node) {
    if (node == null) return 0;
    const univalue = sameAs(node, node.val);
    return (univalue ? 1 : 0) + count(node.left) + count(node.right);
  }

  return count(root);
}
