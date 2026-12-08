class Solution {
    private int best;

    public int longestUnivaluePath(TreeNode root) {
        best = 0;
        down(root);
        return best;
    }

    // Longest run of equal values going down from node, in edges.
    private int down(TreeNode node) {
        if (node == null) {
            return 0;
        }
        int left = down(node.left);
        int right = down(node.right);
        // A branch counts only when its child holds the same value as node.
        int leftRun = node.left != null && node.left.val == node.val ? left + 1 : 0;
        int rightRun = node.right != null && node.right.val == node.val ? right + 1 : 0;
        best = Math.max(best, leftRun + rightRun);
        return Math.max(leftRun, rightRun);
    }
}
