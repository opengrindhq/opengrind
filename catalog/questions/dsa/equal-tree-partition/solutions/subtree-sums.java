class Solution {
    public boolean canSplitEvenly(TreeNode root) {
        // Collect the nodes parents first, so walking the list backwards visits children before their parents.
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, Long> total = new HashMap<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            long s = node.val;
            if (node.left != null) s += total.get(node.left);
            if (node.right != null) s += total.get(node.right);
            total.put(node, s);
        }
        long whole = total.get(root);
        for (int i = 1; i < order.size(); i++) {
            if (2 * total.get(order.get(i)) == whole) return true;
        }
        return false;
    }
}
