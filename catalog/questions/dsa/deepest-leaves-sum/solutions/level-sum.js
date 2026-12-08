function deepestLeavesSum(root) {
  let level = [root];
  let total = 0;
  while (level.length > 0) {
    total = 0;
    const next = [];
    for (const node of level) {
      total += node.val;
      if (node.left) next.push(node.left);
      if (node.right) next.push(node.right);
    }
    level = next;
  }
  return total;
}
