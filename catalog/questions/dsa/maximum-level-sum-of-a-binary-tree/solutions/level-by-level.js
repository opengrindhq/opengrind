function maxLevelSum(root) {
  let queue = [root];
  let bestSum = 0;
  let bestLevel = 0;
  let level = 0;
  while (queue.length > 0) {
    level++;
    let total = 0;
    // Children go in a list of their own, so queue holds this level and nothing else.
    const nextQueue = [];
    for (const node of queue) {
      total += node.val;
      if (node.left) {
        nextQueue.push(node.left);
      }
      if (node.right) {
        nextQueue.push(node.right);
      }
    }
    if (bestLevel === 0 || total > bestSum) {
      bestSum = total;
      bestLevel = level;
    }
    queue = nextQueue;
  }
  return bestLevel;
}
