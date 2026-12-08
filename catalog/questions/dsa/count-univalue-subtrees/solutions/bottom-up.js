function countUnivalueSubtrees(root) {
  let count = 0;

  // True when the subtree under node holds one value; counts each such subtree.
  function univalue(node) {
    if (node == null) return true;
    const leftOk = univalue(node.left);
    const rightOk = univalue(node.right);
    if (!leftOk || !rightOk) return false;
    if (node.left != null && node.left.val !== node.val) return false;
    if (node.right != null && node.right.val !== node.val) return false;
    count++;
    return true;
  }

  univalue(root);
  return count;
}
