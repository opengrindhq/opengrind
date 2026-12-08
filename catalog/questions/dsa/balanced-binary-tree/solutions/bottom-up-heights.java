class Solution {
    public boolean isBalanced(TreeNode root) {
        return height(root) != -1;
    }

    // Returns the height, or -1 when some node below is unbalanced.
    private int height(TreeNode node) {
        if (node == null) return 0;
        int left = height(node.left);
        if (left < 0) return -1;
        int right = height(node.right);
        if (right < 0) return -1;
        if (Math.abs(left - right) > 1) return -1;
        return 1 + Math.max(left, right);
    }
}
