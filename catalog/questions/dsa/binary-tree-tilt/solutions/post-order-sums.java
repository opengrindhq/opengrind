class Solution {
    public long findTilt(TreeNode root) {
        long[] total = new long[1];
        subtreeSum(root, total);
        return total[0];
    }

    private long subtreeSum(TreeNode node, long[] total) {
        if (node == null) return 0;
        long left = subtreeSum(node.left, total);
        long right = subtreeSum(node.right, total);
        long tilt = Math.abs(left - right);
        total[0] += tilt;
        long subtree = left + right + node.val;
        return subtree;
    }
}
