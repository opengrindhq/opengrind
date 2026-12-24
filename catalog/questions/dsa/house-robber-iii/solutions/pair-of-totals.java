class Solution {
    public int rob(TreeNode root) {
        int[] totals = visit(root);
        return Math.max(totals[0], totals[1]);
    }

    // Returns {most gold from this subtree with this chest opened, most with it skipped}.
    private int[] visit(TreeNode node) {
        if (node == null) return new int[] {0, 0};
        int[] left = visit(node.left);
        int[] right = visit(node.right);
        int openedLeft = left[0], skippedLeft = left[1];
        int openedRight = right[0], skippedRight = right[1];
        int opened = node.val + skippedLeft + skippedRight;
        int bestLeft = Math.max(openedLeft, skippedLeft);
        int bestRight = Math.max(openedRight, skippedRight);
        int skipped = bestLeft + bestRight;
        return new int[] {opened, skipped};
    }
}
