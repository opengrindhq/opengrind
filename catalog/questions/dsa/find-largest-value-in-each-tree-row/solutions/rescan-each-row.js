function largestValues(root) {
  const result = [];
  let depth = 0;
  while (true) {
    let best = null;
    const stack = root ? [[root, 0]] : [];
    while (stack.length > 0) {
      const [node, here] = stack.pop();
      if (here === depth && (best === null || node.val > best)) {
        best = node.val;
      }
      for (const child of [node.left, node.right]) {
        if (child) stack.push([child, here + 1]);
      }
    }
    // No node is this deep, so the row above was the last one.
    if (best === null) return result;
    result.push(best);
    depth++;
  }
}
