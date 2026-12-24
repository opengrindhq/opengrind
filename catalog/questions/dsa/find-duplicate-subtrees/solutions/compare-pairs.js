function findDuplicateSubtrees(root) {
  // Two missing children match; a node never matches a missing child.
  const same = (a, b) => {
    if (!a || !b) return !a && !b;
    return a.val === b.val && same(a.left, b.left) && same(a.right, b.right);
  };
  // Every node, level by level: the list grows while it is walked.
  const nodes = [root];
  for (const each of nodes) {
    if (each.left) nodes.push(each.left);
    if (each.right) nodes.push(each.right);
  }
  const answer = [];
  for (let i = 0; i < nodes.length; i++) {
    const node = nodes[i];
    // The first earlier node with the same subtree, or -1.
    let match = -1;
    for (let j = 0; j < i && match < 0; j++) {
      if (same(node, nodes[j])) match = j;
    }
    const reported = match >= 0 && answer.some((kept) => same(node, kept));
    if (match >= 0 && !reported) answer.push(node);
  }
  return answer;
}
