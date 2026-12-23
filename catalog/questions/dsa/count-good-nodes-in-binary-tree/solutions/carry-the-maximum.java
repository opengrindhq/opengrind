class Solution {
    // A node and the largest value on the path above it.
    private static final class Entry {
        final TreeNode node;
        final int above;

        Entry(TreeNode node, int above) {
            this.node = node;
            this.above = above;
        }
    }

    public int goodNodes(TreeNode root) {
        if (root == null) {
            return 0;
        }
        int count = 0;
        // Nothing is above the root, so it starts below every value.
        Deque<Entry> stack = new ArrayDeque<>();
        stack.push(new Entry(root, Integer.MIN_VALUE));
        while (!stack.isEmpty()) {
            Entry entry = stack.pop();
            TreeNode node = entry.node;
            int above = entry.above;
            if (node.val >= above) {
                count++;
            }
            // The largest value above each child: this node is on its path now too.
            int best = Math.max(above, node.val);
            if (node.left != null) {
                stack.push(new Entry(node.left, best));
            }
            if (node.right != null) {
                stack.push(new Entry(node.right, best));
            }
        }
        return count;
    }
}
