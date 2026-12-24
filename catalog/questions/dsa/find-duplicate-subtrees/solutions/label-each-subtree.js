function findDuplicateSubtrees(root) {
  // Each distinct subtree gets a number; 0 stands for a missing child.
  const numbers = new Map();
  const seen = new Map();
  const answer = [];
  const label = (node) => {
    if (!node) return 0;
    const left = label(node.left);
    const right = label(node.right);
    const key = `${node.val},${left},${right}`;
    if (!numbers.has(key)) numbers.set(key, numbers.size + 1);
    const number = numbers.get(key);
    const copies = (seen.get(number) || 0) + 1;
    seen.set(number, copies);
    if (copies === 2) answer.push(node);
    return number;
  };
  label(root);
  return answer;
}
