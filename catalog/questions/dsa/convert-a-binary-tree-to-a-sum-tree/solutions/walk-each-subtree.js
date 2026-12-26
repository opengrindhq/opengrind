function toSumTree(root) {
  const subtreeTotal = (node) => {
    if (!node) return 0;
    return node.val + subtreeTotal(node.left) + subtreeTotal(node.right);
  };
  const visit = (node) => {
    if (!node) return;
    const left = subtreeTotal(node.left);
    const right = subtreeTotal(node.right);
    const newValue = left + right;
    node.val = newValue;
    visit(node.left);
    visit(node.right);
  };
  visit(root);
  return root;
}
