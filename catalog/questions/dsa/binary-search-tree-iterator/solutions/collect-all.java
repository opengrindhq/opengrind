class BSTIterator {
    // One in-order walk, kept as a list. In a search tree this list is already ascending.
    private final List<Integer> values = new ArrayList<>();
    private int pos = 0;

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

    public int next() {
        pos++;
        return values.get(pos - 1);
    }

    public boolean hasNext() {
        return pos < values.size();
    }
}
