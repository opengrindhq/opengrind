class Solution {
    // A node and the open range its value must fall strictly inside: above low, below high.
    private static final class Entry {
        final TreeNode node;
        final long low;
        final long high;

        Entry(TreeNode node, long low, long high) {
            this.node = node;
            this.low = low;
            this.high = high;
        }
    }

    public boolean isValidBst(TreeNode root) {
        // 64-bit ends lie outside every 32-bit value, so they never clash with one.
        Deque<Entry> stack = new ArrayDeque<>();
        stack.push(new Entry(root, Long.MIN_VALUE, Long.MAX_VALUE));
        while (!stack.isEmpty()) {
            Entry entry = stack.pop();
            TreeNode node = entry.node;
            long low = entry.low;
            long high = entry.high;
            if (!(low < node.val && node.val < high)) return false;
            // Going left caps the range at this value; going right raises its floor to it.
            // The right child goes on first, so the left child comes off first.
            if (node.right != null) stack.push(new Entry(node.right, node.val, high));
            if (node.left != null) stack.push(new Entry(node.left, low, node.val));
        }
        return true;
    }
}
