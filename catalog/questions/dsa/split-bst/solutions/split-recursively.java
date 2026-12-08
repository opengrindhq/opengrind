class Solution {
    public List<TreeNode> splitBst(TreeNode root, int target) {
        TreeNode[] parts = split(root, target);
        return Arrays.asList(parts[0], parts[1]);
    }

    // Returns the roots of the small part and the big part of the subtree at node.
    private TreeNode[] split(TreeNode node, int target) {
        if (node == null) return new TreeNode[]{null, null};
        if (node.val <= target) {
            TreeNode[] parts = split(node.right, target);
            node.right = parts[0];
            return new TreeNode[]{node, parts[1]};
        }
        TreeNode[] parts = split(node.left, target);
        node.left = parts[1];
        return new TreeNode[]{parts[0], node};
    }
}
