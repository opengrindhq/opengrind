function maxSumBST(root) {
  let maxSum = 0;

  function dfs(node) {
    if (!node) {
      return [true, 0, Infinity, -Infinity];
    }

    const [leftIsBST, leftSum, leftMin, leftMax] = dfs(node.left);
    const [rightIsBST, rightSum, rightMin, rightMax] = dfs(node.right);

    if (leftIsBST && rightIsBST && leftMax < node.val && node.val < rightMin) {
      const currSum = node.val + leftSum + rightSum;
      if (currSum > maxSum) {
        maxSum = currSum;
      }
      return [
        true,
        currSum,
        Math.min(node.val, leftMin),
        Math.max(node.val, rightMax)
      ];
    }

    return [false, 0, 0, 0];
  }

  dfs(root);
  return maxSum;
}
