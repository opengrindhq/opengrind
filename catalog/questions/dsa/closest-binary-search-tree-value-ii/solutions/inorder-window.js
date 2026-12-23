function closestKValues(root, target, k) {
  // An iterative in-order walk gives the values in sorted order.
  const values = [];
  const stack = [];
  let node = root;
  while (stack.length || node) {
    while (node) {
      stack.push(node);
      node = node.left;
    }
    const current = stack.pop();
    values.push(current.val);
    node = current.right;
  }

  // The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
  let lo = 0, hi = values.length - k;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    // Move the run one place right: one value leaves, one joins. Which is nearer?
    const leaves = values[mid], joins = values[mid + k];
    const before = Math.abs(target - leaves);
    const after = Math.abs(joins - target);
    if (before > after) lo = mid + 1;
    else hi = mid;
  }
  return values.slice(lo, lo + k);
}
