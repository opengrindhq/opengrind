function closestValue(root, target) {
  let best = root;
  let node = root;
  while (node) {
    const gap = Math.abs(node.val - target);
    const bestGap = Math.abs(best.val - target);
    if (gap < bestGap || (gap === bestGap && node.val < best.val)) {
      best = node;
    }
    // The side not taken holds only values farther from the target than this node.
    node = target < node.val ? node.left : node.right;
  }
  return best.val;
}
