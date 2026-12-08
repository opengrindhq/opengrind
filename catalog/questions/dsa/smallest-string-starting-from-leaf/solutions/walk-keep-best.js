function smallestFromLeaf(root) {
  let best = null;
  // letters[d] is the letter of the node at depth d on the path being walked.
  const letters = [];
  const stack = [[root, 0]];
  while (stack.length > 0) {
    const [node, depth] = stack.pop();
    if (depth === letters.length) {
      letters.push(node.val);
    } else {
      letters[depth] = node.val;
    }
    if (!node.left && !node.right) {
      let word = "";
      for (let d = depth; d >= 0; d--) {
        word += String.fromCharCode(97 + letters[d]);
      }
      if (best === null || word < best) {
        best = word;
      }
    }
    if (node.right) stack.push([node.right, depth + 1]);
    if (node.left) stack.push([node.left, depth + 1]);
  }
  return best;
}
