class Solution {
    public int maxBetween(TreeNode root, int x, int y) {
        int low = Math.min(x, y), high = Math.max(x, y);
        Integer best = null;
        // A LinkedList, because an ArrayDeque refuses null and a missing child is null.
        Deque<TreeNode> stack = new LinkedList<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node == null) continue;
            int value = node.val;
            if (low <= value && value <= high && (best == null || value > best)) best = value;
            stack.push(node.left);
            stack.push(node.right);
        }
        return best;
    }
}
