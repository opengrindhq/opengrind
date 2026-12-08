function pathInZigZagTree(label) {
  const path = [label];
  let node = label;
  while (node > 1) {
    const row = node.toString(2).length;
    // Position of the node as if its row ran left to right.
    const normal = row % 2 === 1 ? node : (3 << (row - 1)) - 1 - node;
    let parent = Math.floor(normal / 2);
    // The parent's row may run right to left, so turn its position back into a label.
    if ((row - 1) % 2 === 0) parent = (3 << (row - 2)) - 1 - parent;
    node = parent;
    path.push(node);
  }
  return path.reverse();
}
