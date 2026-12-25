function replaceValueInTree(root) {
  // Record every node with its depth and parent.
  const found = [];
  const stack = [{ node: root, depth: 0, parent: null }];
  while (stack.length > 0) {
    const entry = stack.pop();
    found.push(entry);
    for (const child of [entry.node.left, entry.node.right]) {
      if (child) stack.push({ node: child, depth: entry.depth + 1, parent: entry.node });
    }
  }
  // Work out every new value before writing any, so each total reads original values.
  const totals = [];
  for (const { depth, parent } of found) {
    const cousins = [];
    for (const other of found) {
      if (other.depth === depth && other.parent !== parent) cousins.push(other.node);
    }
    const total = cousins.reduce((sum, cousin) => sum + cousin.val, 0);
    totals.push(total);
  }
  found.forEach(({ node }, i) => {
    node.val = totals[i];
  });
  return root;
}
