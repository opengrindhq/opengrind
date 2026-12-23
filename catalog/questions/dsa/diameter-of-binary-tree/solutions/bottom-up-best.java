class Solution {
    private int best;

    public int diameterOfBinaryTree(TreeNode root) {
        best = 0;
        depth(root);
        return best;
    }

    private int depth(TreeNode node) {
        if (node == null) {
            return 0;
        }
        int left = depth(node.left);
        int right = depth(node.right);
        // bend: the longest path whose highest node is this one.
        int bend = left + right;
        best = Math.max(best, bend);
        // up: what this node hands its parent, its taller side plus the edge to the parent.
        int up = 1 + Math.max(left, right);
        return up;
    }
}
