function longestConsecutive(root) {
  // Length of the longest run that starts at node and goes down.
  function runFrom(node) {
    let longest = 1;
    const nextValue = node.val + 1;
    for (const child of [node.left, node.right]) {
      if (child != null && child.val === nextValue) longest = Math.max(longest, 1 + runFrom(child));
    }
    return longest;
  }

  let best = 0;
  const stack = root != null ? [root] : [];
  while (stack.length > 0) {
    const start = stack.pop();
    const run = runFrom(start);
    best = Math.max(best, run);
    for (const child of [start.left, start.right]) {
      if (child != null) stack.push(child);
    }
  }
  return best;
}
