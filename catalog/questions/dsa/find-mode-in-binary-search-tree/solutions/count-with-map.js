function findMode(root) {
  const counts = new Map();
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    if (node === null) {
      continue;
    }
    const value = node.val;
    const count = (counts.get(value) ?? 0) + 1;
    counts.set(value, count);
    stack.push(node.left);
    stack.push(node.right);
  }
  let best = 0;
  for (const count of counts.values()) {
    best = Math.max(best, count);
  }
  const modes = [];
  for (const [value, count] of counts) {
    if (count === best) {
      modes.push(value);
    }
  }
  return modes;
}
