function countUnivalueSubtrees(root) {
  let count = 0;

  // True when the subtree under node holds one value; counts each such subtree.
  function isUnivalue(node) {
    if (node == null) return true;
    // Ask both sides before deciding, so every subtree below gets counted.
    const leftOk = isUnivalue(node.left);
    const rightOk = isUnivalue(node.right);
    const leftSame = node.left == null || node.left.val === node.val;
    const rightSame = node.right == null || node.right.val === node.val;
    const univalue = leftOk && rightOk && leftSame && rightSame;
    if (univalue) count++;
    return univalue;
  }

  isUnivalue(root);
  return count;
}
