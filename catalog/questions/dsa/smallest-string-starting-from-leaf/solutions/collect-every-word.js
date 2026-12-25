function smallestFromLeaf(root) {
  const words = [];
  const stack = [[root, ""]];
  while (stack.length > 0) {
    const [node, above] = stack.pop();
    const path = above + String.fromCharCode(97 + node.val);
    if (!node.left && !node.right) {
      words.push([...path].reverse().join(""));
    }
    if (node.left) stack.push([node.left, path]);
    if (node.right) stack.push([node.right, path]);
  }
  return words.reduce((best, word) => (word < best ? word : best));
}
