class Solution {
    public boolean isHeap(TreeNode root) {
        if (root == null) return true;
        Queue<TreeNode> q = new LinkedList<>();
        q.add(root);
        boolean gap = false, isMax = true, isMin = true;
        while (!q.isEmpty()) {
            TreeNode node = q.poll();
            if (node == null) { gap = true; continue; }
            if (gap) return false;
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    if (node.val <= child.val) isMax = false;
                    if (node.val >= child.val) isMin = false;
                }
                q.add(child);
            }
        }
        return isMax || isMin;
    }
}
