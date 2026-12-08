class Solution {
    public int longestConsecutive(TreeNode root) {
        if (root == null) return 0;
        int[] best = new int[1];
        walk(root, 1, best);
        return best[0];
    }

    // Walks down from node, where run is the length of the run ending at node.
    private void walk(TreeNode node, int run, int[] best) {
        best[0] = Math.max(best[0], run);
        if (node.left != null) walk(node.left, node.left.val == node.val + 1 ? run + 1 : 1, best);
        if (node.right != null) walk(node.right, node.right.val == node.val + 1 ? run + 1 : 1, best);
    }
}
