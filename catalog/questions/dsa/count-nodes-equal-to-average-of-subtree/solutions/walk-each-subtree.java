class Solution {
    private int count;

    public int averageOfSubtree(TreeNode root) {
        count = 0;
        visit(root);
        return count;
    }

    // Adds up the whole subtree, from nothing.
    private long[] totals(TreeNode node) {
        if (node == null) return new long[] {0, 0};
        long[] left = totals(node.left);
        long[] right = totals(node.right);
        long leftSum = left[0], leftSize = left[1];
        long rightSum = right[0], rightSize = right[1];
        return new long[] {leftSum + rightSum + node.val, leftSize + rightSize + 1};
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        long[] sumAndSize = totals(node);
        long total = sumAndSize[0], size = sumAndSize[1];
        long average = total / size;
        boolean matches = node.val == average;
        if (matches) count++;
        visit(node.left);
        visit(node.right);
    }
}
