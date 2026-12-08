class Solution {
    public int maxPathSumBetweenLeaves(TreeNode root) {
        int[] best = {-1};
        bestBelow(root, best);
        return best[0];
    }

    private int bestBelow(TreeNode node, int[] best) {
        if (node.left == null && node.right == null) {
            return node.val;
        }
        if (node.left == null) {
            return node.val + bestBelow(node.right, best);
        }
        if (node.right == null) {
            return node.val + bestBelow(node.left, best);
        }
        int left = bestBelow(node.left, best);
        int right = bestBelow(node.right, best);
        best[0] = Math.max(best[0], left + node.val + right);
        return node.val + Math.max(left, right);
    }
}
