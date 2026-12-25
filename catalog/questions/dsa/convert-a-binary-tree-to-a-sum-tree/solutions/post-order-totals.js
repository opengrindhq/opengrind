function toSumTree(root) {
  // Returns the total of this subtree's original values.
  const convert = (node) => {
    if (!node) return 0;
    const original = node.val;
    const left = convert(node.left);
    const right = convert(node.right);
    const newValue = left + right;
    const total = original + left + right;
    node.val = newValue;
    return total;
  };
  convert(root);
  return root;
}
