class Solution {
    private void walk(TreeNode node, List<TreeNode> order) {
        if (node == null) return;
        walk(node.left, order);
        order.add(node);
        walk(node.right, order);
    }

    public TreeNode inorderSuccessor(TreeNode root, TreeNode p) {
        List<TreeNode> nodes = new ArrayList<>();
        walk(root, nodes);
        for (int i = 0; i < nodes.size(); i++) {
            if (nodes.get(i).val == p.val) {
                return i + 1 < nodes.size() ? nodes.get(i + 1) : null;
            }
        }
        return null;
    }
}
