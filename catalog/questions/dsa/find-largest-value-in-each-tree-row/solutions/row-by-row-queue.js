function largestValues(root) {
  const result = [];
  let row = root ? [root] : [];
  while (row.length > 0) {
    let best = -Infinity;
    const nextRow = [];
    for (const node of row) {
      best = Math.max(best, node.val);
      if (node.left) nextRow.push(node.left);
      if (node.right) nextRow.push(node.right);
    }
    result.push(best);
    row = nextRow;
  }
  return result;
}
