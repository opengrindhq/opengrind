function smallestFromLeaf(root) {
  let best = null;
  // letters[d] is the letter of the node at depth d on the path being walked.
  const letters = [];
  const stack = [[root, 0]];
  while (stack.length > 0) {
    const [node, depth] = stack.pop();
    const letter = String.fromCharCode(97 + node.val);
    if (depth === letters.length) {
      letters.push(letter);
    } else {
      letters[depth] = letter;
    }
    if (!node.left && !node.right) {
      let word = "";
      for (let d = depth; d >= 0; d--) {
        word += letters[d];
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
