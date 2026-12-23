function closestKValues(root, target, k) {
  // How far each value is from the target.
  const gaps = new Map();
  const stack = [root];
  while (stack.length) {
    const node = stack.pop();
    const gap = Math.abs(node.val - target);
    gaps.set(node.val, gap);
    if (node.left) stack.push(node.left);
    if (node.right) stack.push(node.right);
  }
  // Nearest value first.
  const ordered = [...gaps.keys()].sort((a, b) => gaps.get(a) - gaps.get(b));
  return ordered.slice(0, k);
}
