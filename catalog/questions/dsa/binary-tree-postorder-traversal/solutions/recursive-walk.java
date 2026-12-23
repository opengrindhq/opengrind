class Solution {
    private final List<Integer> result = new ArrayList<>();

    public List<Integer> postorderTraversal(TreeNode root) {
        visit(root);
        return result;
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        visit(node.left);
        visit(node.right);
        int value = node.val;
        result.add(value);
    }
}
