function deepestLeavesSum(root) {
  let below = [root];
  let total = 0;
  while (below.length > 0) {
    const level = below;
    below = [];
    // Every level starts a new total, so only the last level's total survives.
    total = 0;
    for (const node of level) {
      total += node.val;
      if (node.left) below.push(node.left);
      if (node.right) below.push(node.right);
    }
  }
  return total;
}
