function longestConsecutive(root) {
  let best = 0;

  // Walks down from node, where run is the length of the run ending at node.
  function walk(node, run) {
    best = Math.max(best, run);
    // The value a child must hold to continue the run.
    const nextValue = node.val + 1;
    for (const child of [node.left, node.right]) {
      if (child != null) walk(child, child.val === nextValue ? run + 1 : 1);
    }
  }

  if (root != null) walk(root, 1);
  return best;
}
