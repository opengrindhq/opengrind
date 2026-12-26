class BSTIterator {
    private final List<Integer> values = new ArrayList<>();
    private int pos = -1;

    public BSTIterator(TreeNode root) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode current = stack.pop();
            values.add(current.val);
            node = current.right;
        }
    }

    public boolean hasNext() {
        return pos + 1 < values.size();
    }

    public int next() {
        return values.get(++pos);
    }

    public boolean hasPrev() {
        return pos >= 1;
    }

    public int prev() {
        return values.get(--pos);
    }
}
