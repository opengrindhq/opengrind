class Solution {
    public boolean isValidBst(TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        long previous = Long.MIN_VALUE;
        while (node != null || !stack.isEmpty()) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
            if (node.val <= previous) return false;
            previous = node.val;
            node = node.right;
        }
        return true;
    }
}
