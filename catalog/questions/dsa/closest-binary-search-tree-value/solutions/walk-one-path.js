function closestValue(root, target) {
  let best = root.val;
  let node = root;
  while (node) {
    const newGap = Math.abs(node.val - target);
    const bestGap = Math.abs(best - target);
    if (newGap < bestGap || (newGap === bestGap && node.val < best)) {
      best = node.val;
    }
    node = target < node.val ? node.left : node.right;
  }
  return best;
}
