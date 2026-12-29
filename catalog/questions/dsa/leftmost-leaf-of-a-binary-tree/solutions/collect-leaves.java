class Solution {
    private List<Integer> leaves;

    public int leftmostLeaf(TreeNode root) {
        leaves = new ArrayList<>();
        visit(root);
        return leaves.get(0);
    }

    private void visit(TreeNode node) {
        if (node.left == null && node.right == null) leaves.add(node.val);
        if (node.left != null) visit(node.left);
        if (node.right != null) visit(node.right);
    }
}
