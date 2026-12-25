class Solution {
    private int count;

    public int averageOfSubtree(TreeNode root) {
        count = 0;
        visit(root);
        return count;
    }

    // Returns the sum and the size of the subtree at node.
    private long[] visit(TreeNode node) {
        if (node == null) return new long[] {0, 0};
        long[] left = visit(node.left);
        long[] right = visit(node.right);
        long leftSum = left[0], leftSize = left[1];
        long rightSum = right[0], rightSize = right[1];
        long total = leftSum + rightSum + node.val;
        long size = leftSize + rightSize + 1;
        long average = total / size;
        boolean matches = node.val == average;
        if (matches) count++;
        return new long[] {total, size};
    }
}
