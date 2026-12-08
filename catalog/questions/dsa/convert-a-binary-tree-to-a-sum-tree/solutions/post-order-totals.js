function toSumTree(root) {
  // Returns the sum of the original values in this subtree.
  const convert = (node) => {
    if (!node) return 0;
    const original = node.val;
    const left = convert(node.left);
    const right = convert(node.right);
    node.val = left + right;
    return original + left + right;
  };
  convert(root);
  return root;
}
