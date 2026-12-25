class Solution {
    private final List<Integer> out = new ArrayList<>();

    public int[] preorderTraversal(TreeNode root) {
        visit(root);
        return out.stream().mapToInt(Integer::intValue).toArray();
    }

    private void visit(TreeNode node) {
        if (node == null) return;
        int value = node.val;
        out.add(value);
        visit(node.left);
        visit(node.right);
    }
}
