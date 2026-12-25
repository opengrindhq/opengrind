function replaceValueInTree(root) {
  root.val = 0;
  let level = [root];
  while (level.length > 0) {
    // Read every sibling group and the total of the next level before any value is written.
    const groups = [];
    const nextLevel = [];
    let nextTotal = 0;
    for (const node of level) {
      const children = [node.left, node.right].filter(Boolean);
      const childrenSum = children.reduce((total, child) => total + child.val, 0);
      groups.push({ children, childrenSum });
      nextTotal += childrenSum;
      nextLevel.push(...children);
    }
    for (const { children, childrenSum } of groups) {
      const cousinsSum = nextTotal - childrenSum;
      for (const child of children) {
        child.val = cousinsSum;
      }
    }
    level = nextLevel;
  }
  return root;
}
