class Solution {
    private static class SubtreeInfo {
        boolean isBST;
        int sum;
        int minVal;
        int maxVal;

        SubtreeInfo(boolean isBST, int sum, int minVal, int maxVal) {
            this.isBST = isBST;
            this.sum = sum;
            this.minVal = minVal;
            this.maxVal = maxVal;
        }
    }

    private int maxSum = 0;

    public int maxSumBST(TreeNode root) {
        maxSum = 0;
        dfs(root);
        return maxSum;
    }

    private SubtreeInfo dfs(TreeNode node) {
        if (node == null) {
            return new SubtreeInfo(true, 0, Integer.MAX_VALUE, Integer.MIN_VALUE);
        }

        SubtreeInfo left = dfs(node.left);
        SubtreeInfo right = dfs(node.right);

        if (left.isBST && right.isBST && left.maxVal < node.val && node.val < right.minVal) {
            int currSum = node.val + left.sum + right.sum;
            maxSum = Math.max(maxSum, currSum);
            return new SubtreeInfo(
                true,
                currSum,
                Math.min(node.val, left.minVal),
                Math.max(node.val, right.maxVal)
            );
        }

        return new SubtreeInfo(false, 0, 0, 0);
    }
}
