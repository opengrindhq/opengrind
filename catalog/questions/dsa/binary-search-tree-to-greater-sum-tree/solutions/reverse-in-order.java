class Solution {
    private int total;

    public TreeNode bstToGst(TreeNode root) {
        total = 0;
        visit(root);
        return root;
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        visit(node.right);
        int original = node.val;
        total += original;
        node.val = total;
        visit(node.left);
    }
}
