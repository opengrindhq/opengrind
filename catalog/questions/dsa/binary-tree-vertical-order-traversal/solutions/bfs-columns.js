function verticalOrder(root) {
  if (!root) return [];
  const columns = new Map();
  // Breadth-first order visits each row top to bottom, and left before right within a row.
  const queue = [[root, 0]];
  for (let head = 0; head < queue.length; head++) {
    const [node, col] = queue[head];
    if (!columns.has(col)) columns.set(col, []);
    columns.get(col).push(node.val);
    if (node.left) queue.push([node.left, col - 1]);
    if (node.right) queue.push([node.right, col + 1]);
  }
  return [...columns.keys()].sort((a, b) => a - b).map((c) => columns.get(c));
}
