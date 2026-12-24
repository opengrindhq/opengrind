class Solution {
    public int minDepth(TreeNode root) {
        return nearest(root);
    }

    // The fewest nodes on a way down from node to a leaf, node itself included.
    private int nearest(TreeNode node) {
        if (node == null) return 0;
        int left = nearest(node.left);
        int right = nearest(node.right);
        // A missing side has no leaf in it, so its 0 must not be taken.
        int below;
        if (node.left == null) below = right;
        else if (node.right == null) below = left;
        else below = Math.min(left, right);
        int depth = 1 + below;
        return depth;
    }
}
