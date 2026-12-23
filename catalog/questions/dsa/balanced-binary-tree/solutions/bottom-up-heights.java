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
        int gap = Math.abs(left - right);
        if (gap > 1) return -1;
        int taller = Math.max(left, right);
        return 1 + taller;
    }
}
