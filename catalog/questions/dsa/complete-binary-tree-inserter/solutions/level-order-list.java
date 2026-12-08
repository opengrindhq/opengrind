class CBTInserter {
    private TreeNode root;
    private List<TreeNode> nodes = new ArrayList<>();

    public CBTInserter(TreeNode root) {
        this.root = root;
        nodes.add(root);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) nodes.add(node.left);
            if (node.right != null) nodes.add(node.right);
        }
    }

    public int insert(int val) {
        TreeNode child = new TreeNode(val, null, null);
        TreeNode parent = nodes.get((nodes.size() - 1) / 2);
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
