class Solution {
    public int rob(TreeNode root) {
        int[] best = visit(root);
        return Math.max(best[0], best[1]);
    }

    // [0]: best total with this chest opened; [1]: best total with it skipped.
    private int[] visit(TreeNode node) {
        if (node == null) return new int[] {0, 0};
        int[] left = visit(node.left);
        int[] right = visit(node.right);
        int taken = node.val + left[1] + right[1];
        int skipped = Math.max(left[0], left[1]) + Math.max(right[0], right[1]);
        return new int[] {taken, skipped};
    }
}
