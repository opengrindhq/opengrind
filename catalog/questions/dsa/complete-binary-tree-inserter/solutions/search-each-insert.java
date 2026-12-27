class CBTInserter {
    private TreeNode root;

    public CBTInserter(TreeNode root) {
        this.root = root;
    }

    public int insert(int val) {
        Deque<TreeNode> queue = new ArrayDeque<>();
        queue.add(root);
        while (!queue.isEmpty()) {
            TreeNode node = queue.poll();
            if (node.left == null) {
                node.left = new TreeNode(val, null, null);
                return node.val;
            }
            if (node.right == null) {
                node.right = new TreeNode(val, null, null);
                return node.val;
            }
            queue.add(node.left);
            queue.add(node.right);
        }
        return -1; // never reached: a tree always has a free spot
    }

    public TreeNode getRoot() {
        return root;
    }
}
