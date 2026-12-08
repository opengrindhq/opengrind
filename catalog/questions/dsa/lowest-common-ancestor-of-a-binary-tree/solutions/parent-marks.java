class Solution {
    public TreeNode lowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left != null) {
                parent.put(node.left, node);
                stack.push(node.left);
            }
            if (node.right != null) {
                parent.put(node.right, node);
                stack.push(node.right);
            }
        }
        Set<TreeNode> marked = new HashSet<>();
        for (TreeNode node = p; node != null; node = parent.get(node)) {
            marked.add(node);
        }
        TreeNode node = q;
        while (!marked.contains(node)) {
            node = parent.get(node);
        }
        return node;
    }
}
