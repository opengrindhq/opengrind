class Solution {
    private Map<TreeNode, Integer> height = new IdentityHashMap<>();

    private int h(TreeNode node) {
        return node == null ? 0 : height.get(node);
    }

    private void update(TreeNode node) {
        height.put(node, 1 + Math.max(h(node.left), h(node.right)));
    }

    private TreeNode rotateRight(TreeNode y) {
        TreeNode x = y.left;
        y.left = x.right;
        x.right = y;
        update(y);
        update(x);
        return x;
    }

    private TreeNode rotateLeft(TreeNode x) {
        TreeNode y = x.right;
        x.right = y.left;
        y.left = x;
        update(x);
        update(y);
        return y;
    }

    private TreeNode insert(TreeNode node, int value) {
        if (node == null) {
            TreeNode leaf = new TreeNode(value, null, null);
            height.put(leaf, 1);
            return leaf;
        }
        if (value < node.val) node.left = insert(node.left, value);
        else node.right = insert(node.right, value);
        update(node);
        int balance = h(node.left) - h(node.right);
        if (balance > 1) {
            if (value < node.left.val) return rotateRight(node);
            node.left = rotateLeft(node.left);
            return rotateRight(node);
        }
        if (balance < -1) {
            if (value >= node.right.val) return rotateLeft(node);
            node.right = rotateRight(node.right);
            return rotateLeft(node);
        }
        return node;
    }

    public TreeNode buildAvl(int[] values) {
        TreeNode root = null;
        for (int value : values) root = insert(root, value);
        return root;
    }
}
