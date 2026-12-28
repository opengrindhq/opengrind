class Solution {
    public boolean isHeap(TreeNode root) {
        if (root == null) return true;
        // Missing children wait here too, so the walk reads every gap in its place.
        Queue<TreeNode> pending = new LinkedList<>();
        pending.add(root);
        boolean gap = false, isMax = true, isMin = true;
        while (!pending.isEmpty()) {
            TreeNode node = pending.poll();
            if (node == null) { gap = true; continue; }
            if (gap) return false;
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    if (node.val <= child.val) isMax = false;
                    if (node.val >= child.val) isMin = false;
                }
                pending.add(child);
            }
        }
        return isMax || isMin;
    }
}
