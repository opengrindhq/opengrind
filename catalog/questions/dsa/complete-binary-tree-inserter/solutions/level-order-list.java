class CBTInserter {
    private TreeNode root;
    private List<TreeNode> nodes = new ArrayList<>(); // every node in level order

    public CBTInserter(TreeNode root) {
        this.root = root;
        nodes.add(root);
        // The loop also reaches the nodes it adds.
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) nodes.add(node.left);
            if (node.right != null) nodes.add(node.right);
        }
    }

    public int insert(int val) {
        TreeNode child = new TreeNode(val, null, null);
        int k = nodes.size();  // the position the new node takes
        int p = (k - 1) / 2;   // the position of its parent
        TreeNode parent = nodes.get(p);
        if (parent.left == null) {
            parent.left = child;
        } else {
            parent.right = child;
        }
        nodes.add(child);
        return parent.val;
    }

    public TreeNode getRoot() {
        return root;
    }
}
