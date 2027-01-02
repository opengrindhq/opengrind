class Solution {
    public int largestAllOnesSubtree(TreeNode tree) {
        int[] best = {0};
        visit(tree, best);
        return best[0];
    }

    // Reports the size of the island with this node on top, or -1 when its subtree holds water.
    private int visit(TreeNode node, int[] best) {
        if (node == null) return 0;
        int left = visit(node.left, best);
        int right = visit(node.right, best);
        boolean isIsland = node.val == 1 && left >= 0 && right >= 0;
        int report = isIsland ? left + right + 1 : -1;
        best[0] = Math.max(best[0], report);
        return report;
    }
}
