class Solution {
    private final List<Integer> out = new ArrayList<>();

    public List<Integer> inorderTraversal(TreeNode root) {
        visit(root);
        return out;
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        visit(node.left);
        int value = node.val;
        out.add(value);
        visit(node.right);
    }
}
