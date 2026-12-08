function largestBstSize(root) {
  const INF = 1000000000;
  // Preorder list: a parent always comes before its children.
  const order = [];
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    order.push(node);
    if (node.left) stack.push(node.left);
    if (node.right) stack.push(node.right);
  }
  // info: node -> { ok, size, lo, hi }
  const empty = { ok: true, size: 0, lo: INF, hi: -INF };
  const info = new Map();
  let best = 0;
  for (let k = order.length - 1; k >= 0; k--) {
    const node = order[k];
    const left = node.left ? info.get(node.left) : empty;
    const right = node.right ? info.get(node.right) : empty;
    if (left.ok && right.ok && left.hi < node.val && node.val < right.lo) {
      const size = left.size + right.size + 1;
      best = Math.max(best, size);
      info.set(node, { ok: true, size, lo: Math.min(left.lo, node.val), hi: Math.max(right.hi, node.val) });
    } else {
      info.set(node, { ok: false, size: 0, lo: 0, hi: 0 });
    }
  }
  return best;
}
