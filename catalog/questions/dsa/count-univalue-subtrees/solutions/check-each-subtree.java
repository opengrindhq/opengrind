class Solution {
    public int countUnivalueSubtrees(TreeNode root) {
        return count(root);
    }

    // True when every node from here down holds this value. Stops at the first that doesn't.
    private boolean sameAs(TreeNode node, int value) {
        if (node == null) return true;
        return node.val == value && sameAs(node.left, value) && sameAs(node.right, value);
    }

    private int count(TreeNode node) {
        if (node == null) return 0;
        boolean univalue = sameAs(node, node.val);
        return (univalue ? 1 : 0) + count(node.left) + count(node.right);
    }
}
