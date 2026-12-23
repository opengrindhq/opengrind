/**
 * @param {TreeNode} root
 * @return {void} Do not return anything, modify root in-place instead.
 */
function recoverTree(root) {
  const nodes = [];
  const stack = [root];
  while (stack.length > 0) {
    const node = stack.pop();
    if (node === null) continue;
    nodes.push(node);
    stack.push(node.left);
    stack.push(node.right);
  }

  const readInOrder = (top) => {
    const read = [];
    const pending = [];
    let node = top;
    while (pending.length > 0 || node !== null) {
      while (node !== null) {
        pending.push(node);
        node = node.left;
      }
      node = pending.pop();
      read.push(node.val);
      node = node.right;
    }
    return read;
  };

  for (let i = 0; i < nodes.length; i++) {
    for (let j = i + 1; j < nodes.length; j++) {
      const a = nodes[i];
      const b = nodes[j];
      [a.val, b.val] = [b.val, a.val];
      const values = readInOrder(root);
      const falls = [];
      for (let k = 1; k < values.length; k++) {
        if (values[k - 1] >= values[k]) falls.push(k);
      }
      if (falls.length === 0) return;
      [a.val, b.val] = [b.val, a.val];
    }
  }
}
