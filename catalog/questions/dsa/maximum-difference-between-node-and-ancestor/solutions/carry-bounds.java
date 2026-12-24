class Solution {
    private record Entry(TreeNode node, int low, int high) {}

    public int maxAncestorDiff(TreeNode root) {
        int best = 0;
        // Each entry: a node, and the smallest and largest value above it. Nothing is above the root, so it gets its own.
        Deque<Entry> stack = new ArrayDeque<>();
        stack.push(new Entry(root, root.val, root.val));
        while (!stack.isEmpty()) {
            Entry entry = stack.pop();
            TreeNode node = entry.node();
            int low = entry.low(), high = entry.high();
            int over = node.val - low;
            int under = high - node.val;
            int gap = Math.max(over, under);
            best = Math.max(best, gap);
            // This node is above its children, so it counts for them.
            int nextLow = Math.min(low, node.val);
            int nextHigh = Math.max(high, node.val);
            if (node.left != null) stack.push(new Entry(node.left, nextLow, nextHigh));
            if (node.right != null) stack.push(new Entry(node.right, nextLow, nextHigh));
        }
        return best;
    }
}
