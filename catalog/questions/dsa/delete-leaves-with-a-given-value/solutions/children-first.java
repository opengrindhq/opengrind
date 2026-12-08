class Solution {
    public TreeNode removeLeafNodes(TreeNode root, int target) {
        if (root == null) return null;
        // Each node comes before its descendants in this list, so walking it backwards judges children first.
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Set<TreeNode> gone = Collections.newSetFromMap(new IdentityHashMap<TreeNode, Boolean>());
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            if (node.left != null && gone.contains(node.left)) node.left = null;
            if (node.right != null && gone.contains(node.right)) node.right = null;
            if (node.left == null && node.right == null && node.val == target) gone.add(node);
        }
        return gone.contains(root) ? null : root;
    }
}
