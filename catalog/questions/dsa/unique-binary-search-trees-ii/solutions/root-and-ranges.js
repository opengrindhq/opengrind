function generateTrees(n) {
  const build = (low, high) => {
    if (low > high) return [null];
    const trees = [];
    for (let root = low; root <= high; root++) {
      for (const left of build(low, root - 1)) {
        for (const right of build(root + 1, high)) {
          trees.push(new TreeNode(root, left, right));
        }
      }
    }
    return trees;
  };
  return build(1, n);
}
