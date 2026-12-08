function maxLevelSum(root) {
  let frontier = [root];
  let bestSum = 0;
  let bestLevel = 0;
  let level = 0;
  while (frontier.length > 0) {
    level++;
    let total = 0;
    const next = [];
    for (const node of frontier) {
      total += node.val;
      if (node.left) {
        next.push(node.left);
      }
      if (node.right) {
        next.push(node.right);
      }
    }
    if (bestLevel === 0 || total > bestSum) {
      bestSum = total;
      bestLevel = level;
    }
    frontier = next;
  }
  return bestLevel;
}
