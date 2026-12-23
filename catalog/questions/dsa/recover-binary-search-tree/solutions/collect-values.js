/**
 * @param {TreeNode} root
 * @return {void} Do not return anything, modify root in-place instead.
 */
function recoverTree(root) {
  const nodes = [];
  const values = [];
  const pending = [];
  let node = root;
  while (pending.length > 0 || node !== null) {
    while (node !== null) {
      pending.push(node);
      node = node.left;
    }
    node = pending.pop();
    nodes.push(node);
    values.push(node.val);
    node = node.right;
  }

  let first = null;
  let second = null;
  for (let k = 0; k < nodes.length - 1; k++) {
    const earlier = values[k];
    const later = values[k + 1];
    if (earlier > later) {
      if (first === null) first = nodes[k];
      second = nodes[k + 1];
    }
  }
  const swapped = first.val;
  first.val = second.val;
  second.val = swapped;
}
