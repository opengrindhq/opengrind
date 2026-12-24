class Solution {
    private int moves;

    public int distributeCoins(TreeNode root) {
        moves = 0;
        visit(root);
        return moves;
    }

    // Coins and nodes in the branch hanging from node, node included.
    private int[] branch(TreeNode node) {
        if (node == null) return new int[] {0, 0};
        int[] l = branch(node.left);
        int[] r = branch(node.right);
        return new int[] {node.val + l[0] + r[0], 1 + l[1] + r[1]};
    }

    // Price the edge above each child, then go down into that child.
    private void visit(TreeNode node) {
        if (node == null) return;
        for (TreeNode child : new TreeNode[] {node.left, node.right}) {
            if (child != null) {
                int[] counts = branch(child);
                int coins = counts[0];
                int nodes = counts[1];
                int gap = Math.abs(coins - nodes);
                moves += gap;
                visit(child);
            }
        }
    }
}
