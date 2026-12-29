class Solution {
    // A node and the range of values that fit in its place: low to high, both included.
    private static final class Entry {
        final TreeNode node;
        final int low;
        final int high;

        Entry(TreeNode node, int low, int high) {
            this.node = node;
            this.low = low;
            this.high = high;
        }
    }

    public boolean isDeadEnd(TreeNode root) {
        // Positive values start at 1. MAX_VALUE is far above every value, so it stands for no upper limit.
        Deque<Entry> stack = new ArrayDeque<>();
        if (root != null) stack.push(new Entry(root, 1, Integer.MAX_VALUE));
        while (!stack.isEmpty()) {
            Entry entry = stack.pop();
            TreeNode node = entry.node;
            int low = entry.low;
            int high = entry.high;
            if (node.left == null && node.right == null) {
                // Only the leaf's own value fits here, so nothing is left for a child.
                if (low == high) return true;
            }
            // Going left ends the range just below this value; going right starts it just above.
            if (node.left != null) stack.push(new Entry(node.left, low, node.val - 1));
            if (node.right != null) stack.push(new Entry(node.right, node.val + 1, high));
        }
        return false;
    }
}
