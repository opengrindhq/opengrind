class Solution {
    public boolean isSubtree(TreeNode root, TreeNode subRoot) {
        Deque<TreeNode> nodes = new ArrayDeque<>();
        if (root != null) {
            nodes.push(root);
        }
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            if (sameTree(node, subRoot)) {
                return true;
            }
            if (node.left != null) {
                nodes.push(node.left);
            }
            if (node.right != null) {
                nodes.push(node.right);
            }
        }
        return false;
    }

    private boolean sameTree(TreeNode a, TreeNode b) {
        Deque<TreeNode[]> pending = new ArrayDeque<>();
        pending.push(new TreeNode[] {a, b});
        while (!pending.isEmpty()) {
            TreeNode[] pair = pending.pop();
            TreeNode x = pair[0];
            TreeNode y = pair[1];
            if (x == null || y == null) {
                if (x != y) {
                    return false;
                }
                continue;
            }
            if (x.val != y.val) {
                return false;
            }
            pending.push(new TreeNode[] {x.left, y.left});
            pending.push(new TreeNode[] {x.right, y.right});
        }
        return true;
    }
}
