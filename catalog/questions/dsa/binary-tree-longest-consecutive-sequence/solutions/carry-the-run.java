class Solution {
    private int best;

    public int longestConsecutive(TreeNode root) {
        best = 0;
        if (root != null) walk(root, 1);
        return best;
    }

    // Walks down from node, where run is the length of the run ending at node.
    private void walk(TreeNode node, int run) {
        best = Math.max(best, run);
        // The value a child must hold to continue the run.
        int nextValue = node.val + 1;
        if (node.left != null) walk(node.left, node.left.val == nextValue ? run + 1 : 1);
        if (node.right != null) walk(node.right, node.right.val == nextValue ? run + 1 : 1);
    }
}
