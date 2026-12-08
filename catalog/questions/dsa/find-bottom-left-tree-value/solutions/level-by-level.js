function findBottomLeftValue(root) {
  let row = [root];
  for (;;) {
    const below = [];
    for (const node of row) {
      if (node.left) below.push(node.left);
      if (node.right) below.push(node.right);
    }
    if (below.length === 0) return row[0].val;
    row = below;
  }
}
