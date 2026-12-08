class BSTIterator {
    // Nodes still waiting to be returned; the top is the next value.
    private final Deque<TreeNode> pending = new ArrayDeque<>();

    public BSTIterator(TreeNode root) {
        pushLeft(root);
    }

    private void pushLeft(TreeNode node) {
        while (node != null) {
            pending.push(node);
            node = node.left;
        }
    }

    public int next() {
        TreeNode node = pending.pop();
        pushLeft(node.right);
        return node.val;
    }

    public boolean hasNext() {
        return !pending.isEmpty();
    }
}
