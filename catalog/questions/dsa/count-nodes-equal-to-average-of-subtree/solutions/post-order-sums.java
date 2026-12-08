class Solution {
    private int count;

    public int averageOfSubtree(TreeNode root) {
        count = 0;
        visit(root);
        return count;
    }

    // Returns {sum, size} of the subtree at node.
    private long[] visit(TreeNode node) {
        if (node == null) return new long[] {0, 0};
        long[] left = visit(node.left);
        long[] right = visit(node.right);
        long sum = left[0] + right[0] + node.val;
        long size = left[1] + right[1] + 1;
        if (node.val == sum / size) count++;
        return new long[] {sum, size};
    }
}
