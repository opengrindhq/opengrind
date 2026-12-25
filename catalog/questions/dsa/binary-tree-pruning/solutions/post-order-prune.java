class Solution {
    public TreeNode pruneTree(TreeNode root) {
        return prune(root);
    }

    // Returns the node if it stays, otherwise null. Both children are settled first.
    private TreeNode prune(TreeNode node) {
        if (node == null) return null;
        node.left = prune(node.left);
        node.right = prune(node.right);
        boolean keep = node.val == 1 || node.left != null || node.right != null;
        return keep ? node : null;
    }
}
