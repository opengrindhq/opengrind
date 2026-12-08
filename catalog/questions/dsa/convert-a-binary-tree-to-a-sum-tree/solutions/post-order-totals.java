class Solution {
    public TreeNode toSumTree(TreeNode root) {
        convert(root);
        return root;
    }

    // Returns the sum of the original values in this subtree.
    private int convert(TreeNode node) {
        if (node == null) return 0;
        int original = node.val;
        int left = convert(node.left);
        int right = convert(node.right);
        node.val = left + right;
        return original + left + right;
    }
}
