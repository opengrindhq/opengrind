function closestValue(root, target) {
  let best = root;
  const waiting = [root];
  while (waiting.length > 0) {
    const node = waiting.pop();
    const gap = Math.abs(node.val - target);
    const bestGap = Math.abs(best.val - target);
    if (gap < bestGap || (gap === bestGap && node.val < best.val)) {
      best = node;
    }
    if (node.right) waiting.push(node.right);
    if (node.left) waiting.push(node.left);
  }
  return best.val;
}
