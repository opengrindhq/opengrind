class Solution {
    public int countEqualSubtreeSums(TreeNode root) {
        if (root == null) return 0;
        int count = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            long left = sideSum(node.left);
            long right = sideSum(node.right);
            boolean passes = left == node.val && right == node.val;
            if (passes) count++;
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
        }
        return count;
    }

    // Add up every value in one subtree, from scratch. An empty one sums to 0.
    private long sideSum(TreeNode top) {
        long total = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (top != null) stack.push(top);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            total += node.val;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return total;
    }
}
