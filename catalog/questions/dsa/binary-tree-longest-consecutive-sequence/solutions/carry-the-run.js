function longestConsecutive(root) {
  if (root == null) return 0;
  let best = 0;

  // Walks down from node, where run is the length of the run ending at node.
  function walk(node, run) {
    if (run > best) best = run;
    if (node.left != null) walk(node.left, node.left.val === node.val + 1 ? run + 1 : 1);
    if (node.right != null) walk(node.right, node.right.val === node.val + 1 ? run + 1 : 1);
  }

  walk(root, 1);
  return best;
}
