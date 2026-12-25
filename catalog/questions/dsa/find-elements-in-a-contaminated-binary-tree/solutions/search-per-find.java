class FindElements {
    private record Entry(TreeNode node, int value) {}

    private final TreeNode root;

    public FindElements(TreeNode root) {
        this.root = root;
    }

    public boolean find(int target) {
        // Walk the tree again for every call, passing each node's value down from its parent.
        Deque<Entry> stack = new ArrayDeque<>();
        stack.push(new Entry(root, 0));
        while (!stack.isEmpty()) {
            Entry entry = stack.pop();
            TreeNode node = entry.node();
            int value = entry.value();
            if (value == target) return true;
            if (node.left != null) stack.push(new Entry(node.left, 2 * value + 1));
            if (node.right != null) stack.push(new Entry(node.right, 2 * value + 2));
        }
        return false;
    }
}
