class Solution {
    public long findTilt(TreeNode root) {
        long[] total = new long[1];
        visit(root, total);
        return total[0];
    }

    // Adds up every value in the subtree, from nothing.
    private long subtreeSum(TreeNode node) {
        if (node == null) return 0;
        return node.val + subtreeSum(node.left) + subtreeSum(node.right);
    }

    private void visit(TreeNode node, long[] total) {
        if (node == null) return;
        long left = subtreeSum(node.left);
        long right = subtreeSum(node.right);
        long tilt = Math.abs(left - right);
        total[0] += tilt;
        visit(node.left, total);
        visit(node.right, total);
    }
}
