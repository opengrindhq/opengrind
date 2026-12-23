function maxSumBST(root) {
  // The empty tree is a search tree with sum 0.
  let maxSum = 0;

  // Reports [is a search tree, sum, smallest value, largest value] for the subtree at node.
  function dfs(node) {
    if (!node) {
      // An empty side never blocks its parent: its smallest is above everything, its largest below.
      return [true, 0, Infinity, -Infinity];
    }

    const [leftIsBST, leftSum, leftMin, leftMax] = dfs(node.left);
    const [rightIsBST, rightSum, rightMin, rightMax] = dfs(node.right);

    const isBST = leftIsBST && rightIsBST && leftMax < node.val && node.val < rightMin;
    let currSum = 0;
    let minVal = 0;
    let maxVal = 0;
    if (isBST) {
      currSum = node.val + leftSum + rightSum;
      minVal = Math.min(node.val, leftMin);
      maxVal = Math.max(node.val, rightMax);
      maxSum = Math.max(maxSum, currSum);
    }

    const report = [isBST, currSum, minVal, maxVal];
    return report;
  }

  dfs(root);
  return maxSum;
}
