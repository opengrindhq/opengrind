class Solution {
    public int countEqualSubtreeSums(TreeNode root) {
        if (root == null) return 0;
        // Parents come before their children in `order`, so walk it backwards.
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, Long> sums = new HashMap<>();
        int count = 0;
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            long left = node.left != null ? sums.get(node.left) : 0;
            long right = node.right != null ? sums.get(node.right) : 0;
            long total = left + right + node.val;
            sums.put(node, total);
            boolean passes = left == node.val && right == node.val;
            if (passes) count++;
        }
        return count;
    }
}
