function allPossibleFBT(n) {
  const memo = new Map();

  function build(m) {
    if (m % 2 === 0) return [];
    if (m === 1) return [new TreeNode(0, null, null)];
    if (memo.has(m)) return memo.get(m);
    const trees = [];
    for (let left = 1; left <= m - 2; left += 2) {
      const right = m - 1 - left;
      const leftTrees = build(left);
      const rightTrees = build(right);
      for (const leftTree of leftTrees) {
        for (const rightTree of rightTrees) {
          const tree = new TreeNode(0, leftTree, rightTree);
          trees.push(tree);
        }
      }
    }
    memo.set(m, trees);
    return trees;
  }

  return build(n);
}
