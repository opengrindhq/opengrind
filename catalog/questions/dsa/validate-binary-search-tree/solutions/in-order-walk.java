class Solution {
    public boolean isValidBst(TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        // Below every 32-bit value, so the first value visited always passes.
        long previous = Long.MIN_VALUE;
        while (node != null || !stack.isEmpty()) {
            // Go down the left side, keeping each node on the stack to come back to.
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode current = stack.pop();
            // A valid tree gives strictly increasing values in this walk, so one previous value is enough.
            if (current.val <= previous) return false;
            previous = current.val;
            node = current.right;
        }
        return true;
    }
}
