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
        TreeNode ancestor = p;
        while (ancestor != null) {
            marked.add(ancestor);
            ancestor = parent.get(ancestor);
        }
        TreeNode candidate = q;
        while (!marked.contains(candidate)) {
            candidate = parent.get(candidate);
        }
        return candidate;
    }
}
