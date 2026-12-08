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
    node = stack.pop();
    values.push(node.val);
    node = node.right;
  }

  // The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
  let lo = 0, hi = values.length - k;
  while (lo < hi) {
    const mid = (lo + hi) >> 1;
    if (Math.abs(target - values[mid]) > Math.abs(values[mid + k] - target)) lo = mid + 1;
    else hi = mid;
  }
  return values.slice(lo, lo + k);
}
