class Solution {
    private int moves;

    public int distributeCoins(TreeNode root) {
        moves = 0;
        settle(root);
        return moves;
    }

    // The coins this branch sends up. A negative value means it needs coins from above.
    private int settle(TreeNode node) {
        if (node == null) return 0;
        int left = settle(node.left);
        int right = settle(node.right);
        moves += Math.abs(left) + Math.abs(right);
        return node.val + left + right - 1;
    }
}
