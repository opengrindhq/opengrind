class Solution {
    public boolean isSameTree(TreeNode p, TreeNode q) {
        // Each entry is a pair of places: a node of p and the node in the same place in q.
        java.util.ArrayDeque<TreeNode[]> queue = new java.util.ArrayDeque<>();
        queue.add(new TreeNode[] {p, q});
        while (!queue.isEmpty()) {
            TreeNode[] pair = queue.poll();
            TreeNode a = pair[0];
            TreeNode b = pair[1];
            if (a == null && b == null) {
                continue;
            }
            if (a == null || b == null || a.val != b.val) {
                return false;
            }
            queue.add(new TreeNode[] {a.left, b.left});
            queue.add(new TreeNode[] {a.right, b.right});
        }
        return true;
    }
}
