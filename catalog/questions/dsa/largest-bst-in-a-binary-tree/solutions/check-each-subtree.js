function largestBstSize(root) {
  const nodes = [];
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    if (!node) continue;
    nodes.push(node);
    stack.push(node.left);
    stack.push(node.right);
  }
  let best = 0;
  for (const top of nodes) {
    // In-order values of this subtree; a search tree gives strictly increasing values.
    const values = [];
    const path = [];
    let cur = top;
    while (path.length > 0 || cur) {
      while (cur) {
        path.push(cur);
        cur = cur.left;
      }
      cur = path.pop();
      values.push(cur.val);
      cur = cur.right;
    }
    let rising = true;
    for (let i = 0; i + 1 < values.length; i++) {
      if (values[i] >= values[i + 1]) rising = false;
    }
    if (rising) best = Math.max(best, values.length);
  }
  return best;
}
