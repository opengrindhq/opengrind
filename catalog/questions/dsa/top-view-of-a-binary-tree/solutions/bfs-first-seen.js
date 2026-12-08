function topView(root) {
  const seen = new Map(); // column -> value of the first node met there
  const queue = [[root, 0]];
  for (let i = 0; i < queue.length; i++) {
    const [node, col] = queue[i];
    if (!seen.has(col)) seen.set(col, node.val);
    if (node.left) queue.push([node.left, col - 1]);
    if (node.right) queue.push([node.right, col + 1]);
  }
  return [...seen.keys()].sort((a, b) => a - b).map((c) => seen.get(c));
}
