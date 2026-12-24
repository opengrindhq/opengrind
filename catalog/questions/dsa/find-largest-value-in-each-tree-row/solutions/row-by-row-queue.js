function largestValues(root) {
  const result = [];
  let row = root ? [root] : [];
  while (row.length > 0) {
    // Start from a value in this row, not from 0: every value may be negative.
    let best = row[0].val;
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
