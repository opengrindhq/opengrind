class Solution {
    private final List<Integer> result = new ArrayList<>();

    public List<Integer> inorderTraversal(TreeNode root) {
        visit(root);
        return result;
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        visit(node.left);
        int value = node.val;
        result.add(value);
        visit(node.right);
    }
}
