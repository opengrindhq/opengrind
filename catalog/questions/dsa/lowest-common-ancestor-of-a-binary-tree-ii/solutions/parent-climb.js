function lowestCommonAncestor(root, p, q) {
  // One pass records each node's parent. Values are distinct, so a value identifies its node.
  const parent = new Map();
  const present = new Set([root.val]);
  const stack = [root];
  while (stack.length) {
    const node = stack.pop();
    for (const child of [node.left, node.right]) {
      if (child) {
        parent.set(child.val, node.val);
        present.add(child.val);
        stack.push(child);
      }
    }
  }
  if (!present.has(p) || !present.has(q)) return [];

  // Collect p and each of its ancestors, then climb from q until we reach that set.
  const ancestors = new Set([p]);
  let above = p;
  while (parent.has(above)) {
    above = parent.get(above);
    ancestors.add(above);
  }
  let candidate = q;
  while (!ancestors.has(candidate)) candidate = parent.get(candidate);
  return [candidate];
}
