class Solution {
    public int diameterOfBinaryTree(TreeNode root) {
        return best(root);
    }

    // The most nodes on a way down from node, which is also the edges from its parent down to there.
    private int height(TreeNode node) {
        if (node == null) {
            return 0;
        }
        return 1 + Math.max(height(node.left), height(node.right));
    }

    private int best(TreeNode node) {
        if (node == null) {
            return 0;
        }
        int left = height(node.left);
        int right = height(node.right);
        // bend: the longest path whose highest node is this one.
        int bend = left + right;
        return Math.max(bend, Math.max(best(node.left), best(node.right)));
    }
}
