function deepestLeavesSum(root) {
  let level = [root];
  let total = 0;
  while (level.length > 0) {
    total = 0;
    const below = [];
    for (const node of level) {
      total += node.val;
      if (node.left) below.push(node.left);
      if (node.right) below.push(node.right);
    }
    level = below;
  }
  return total;
}
