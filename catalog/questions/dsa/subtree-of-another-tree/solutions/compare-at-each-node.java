class Solution {
    public boolean isSubtree(TreeNode root, TreeNode subRoot) {
        Deque<TreeNode> nodes = new ArrayDeque<>();
        if (root != null) {
            nodes.push(root);
        }
        while (!nodes.isEmpty()) {
            TreeNode start = nodes.pop();
            if (same(start, subRoot)) {
                return true;
            }
            for (TreeNode child : new TreeNode[] {start.left, start.right}) {
                if (child != null) {
                    nodes.push(child);
                }
            }
        }
        return false;
    }

    private boolean same(TreeNode start, TreeNode sub) {
        Deque<TreeNode[]> waiting = new ArrayDeque<>();
        waiting.push(new TreeNode[] {start, sub});
        while (!waiting.isEmpty()) {
            TreeNode[] pair = waiting.pop();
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
            waiting.push(new TreeNode[] {x.left, y.left});
            waiting.push(new TreeNode[] {x.right, y.right});
        }
        return true;
    }
}
