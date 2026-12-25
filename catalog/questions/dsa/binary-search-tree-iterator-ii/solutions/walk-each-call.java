class BSTIterator {
    private final TreeNode root;
    private int pos = -1;

    public BSTIterator(TreeNode root) {
        this.root = root;
    }

    private List<Integer> _values() {
        List<Integer> out = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode current = stack.pop();
            out.add(current.val);
            node = current.right;
        }
        return out;
    }

    public boolean hasNext() {
        List<Integer> values = _values();
        return pos + 1 < values.size();
    }

    public int next() {
        pos += 1;
        List<Integer> values = _values();
        return values.get(pos);
    }

    public boolean hasPrev() {
        return pos >= 1;
    }

    public int prev() {
        pos -= 1;
        List<Integer> values = _values();
        return values.get(pos);
    }
}
