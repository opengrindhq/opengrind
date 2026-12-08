function checkChildrenSum(root) {
  const queue = [root];
  for (let i = 0; i < queue.length; i++) {
    const node = queue[i];
    if (!node.left && !node.right) continue; // leaves have nothing to check
    let total = 0;
    if (node.left) {
      total += node.left.val;
      queue.push(node.left);
    }
    if (node.right) {
      total += node.right.val;
      queue.push(node.right);
    }
    if (node.val !== total) return false;
  }
  return true;
}
