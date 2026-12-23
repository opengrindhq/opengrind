class Solution {
    // What each subtree reports to its parent.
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

    // The empty tree is a search tree with sum 0.
    private int maxSum = 0;

    public int maxSumBST(TreeNode root) {
        maxSum = 0;
        dfs(root);
        return maxSum;
    }

    private SubtreeInfo dfs(TreeNode node) {
        if (node == null) {
            // An empty side never blocks its parent: its smallest is above everything, its largest below.
            return new SubtreeInfo(true, 0, Integer.MAX_VALUE, Integer.MIN_VALUE);
        }

        SubtreeInfo left = dfs(node.left);
        SubtreeInfo right = dfs(node.right);

        boolean isBST = left.isBST && right.isBST && left.maxVal < node.val && node.val < right.minVal;
        int currSum = 0;
        int minVal = 0;
        int maxVal = 0;
        if (isBST) {
            currSum = node.val + left.sum + right.sum;
            minVal = Math.min(node.val, left.minVal);
            maxVal = Math.max(node.val, right.maxVal);
            maxSum = Math.max(maxSum, currSum);
        }

        SubtreeInfo report = new SubtreeInfo(isBST, currSum, minVal, maxVal);
        return report;
    }
}
