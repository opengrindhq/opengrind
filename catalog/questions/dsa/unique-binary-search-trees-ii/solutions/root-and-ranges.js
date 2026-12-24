function generateTrees(n) {
  const build = (low, high) => {
    // An empty range gives one empty tree, so a missing child is allowed.
    if (low > high) return [null];
    const trees = [];
    for (let root = low; root <= high; root++) {
      const lefts = build(low, root - 1);
      const rights = build(root + 1, high);
      for (const left of lefts) {
        for (const right of rights) {
          const tree = new TreeNode(root, left, right);
          trees.push(tree);
        }
      }
    }
    return trees;
  };
  const trees = build(1, n);
  return trees;
}
