function deepestLeavesSum(root) {
  let answer = 0;
  let depth = 0;
  while (true) {
    let total = 0;
    let found = false;
    const stack = [[root, 0]];
    while (stack.length > 0) {
      const [node, d] = stack.pop();
      if (d === depth) {
        total += node.val;
        found = true;
      } else {
        if (node.left) stack.push([node.left, d + 1]);
        if (node.right) stack.push([node.right, d + 1]);
      }
    }
    if (!found) return answer;
    answer = total;
    depth++;
  }
}
