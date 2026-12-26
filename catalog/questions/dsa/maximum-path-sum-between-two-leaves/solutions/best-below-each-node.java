class Solution {
    public int maxPathSumBetweenLeaves(TreeNode root) {
        int[] best = {-1};
        bestBelow(root, best);
        return best[0];
    }

    // up: the largest sum on a path down from this node to a leaf, this node included.
    private int bestBelow(TreeNode node, int[] best) {
        if (node.left == null && node.right == null) {
            int up = node.val;
            return up;
        }
        if (node.left == null) {
            int right = bestBelow(node.right, best);
            int up = node.val + right;
            return up;
        }
        if (node.right == null) {
            int left = bestBelow(node.left, best);
            int up = node.val + left;
            return up;
        }
        int left = bestBelow(node.left, best);
        int right = bestBelow(node.right, best);
        // total: the largest path whose highest node is this one.
        int total = left + node.val + right;
        best[0] = Math.max(best[0], total);
        // A path that goes on to the parent can use only one side.
        int up = node.val + Math.max(left, right);
        return up;
    }
}
