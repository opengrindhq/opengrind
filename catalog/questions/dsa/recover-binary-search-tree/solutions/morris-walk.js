/**
 * @param {TreeNode} root
 * @return {void} Do not return anything, modify root in-place instead.
 */
function recoverTree(root) {
  let first = null;
  let second = null;
  let previous = null;
  const visit = (node) => {
    if (previous !== null && previous.val > node.val) {
      if (first === null) first = previous;
      second = node;
    }
    previous = node;
  };

  let node = root;
  while (node !== null) {
    if (node.left === null) {
      visit(node);
      node = node.right;
    } else {
      let predecessor = node.left;
      while (predecessor.right !== null && predecessor.right !== node) {
        predecessor = predecessor.right;
      }
      if (predecessor.right === null) {
        predecessor.right = node;
        node = node.left;
      } else {
        predecessor.right = null;
        visit(node);
        node = node.right;
      }
    }
  }
  if (first !== null && second !== null) {
    const swapped = first.val;
    first.val = second.val;
    second.val = swapped;
  }
}
