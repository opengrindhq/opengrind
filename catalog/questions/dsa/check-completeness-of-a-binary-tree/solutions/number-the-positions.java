class Solution {
    // Number the nodes as a heap would: the root is 1, and a node's children are 2p and 2p + 1.
    public boolean isCompleteTree(TreeNode root) {
        int total = count(root);
        return fits(root, 1, total);
    }

    private int count(TreeNode node) {
        return node == null ? 0 : 1 + count(node.left) + count(node.right);
    }

    // A tree is complete exactly when every node's number is at most the total.
    private boolean fits(TreeNode node, int number, int total) {
        if (node == null) return true;
        if (number > total) return false;
        return fits(node.left, 2 * number, total) && fits(node.right, 2 * number + 1, total);
    }
}
