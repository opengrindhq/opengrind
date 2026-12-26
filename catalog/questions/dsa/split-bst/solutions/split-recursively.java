class Solution {
    public List<TreeNode> splitBst(TreeNode root, int target) {
        TreeNode[] whole = split(root, target);
        TreeNode small = whole[0], big = whole[1];
        return Arrays.asList(small, big);
    }

    // Splits the subtree at node. Returns the top of its small part and of its big part.
    private TreeNode[] split(TreeNode node, int target) {
        if (node == null) return new TreeNode[]{null, null};
        TreeNode[] parts;
        if (node.val <= target) {
            TreeNode[] below = split(node.right, target);
            TreeNode small = below[0], big = below[1];
            node.right = small;
            parts = new TreeNode[]{node, big};
        } else {
            TreeNode[] below = split(node.left, target);
            TreeNode small = below[0], big = below[1];
            node.left = big;
            parts = new TreeNode[]{small, node};
        }
        return parts;
    }
}
