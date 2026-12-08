class Solution {
    public boolean isCompleteTree(TreeNode root) {
        // Missing children go into the queue as null, so the walk sees every gap in order.
        // LinkedList is used because ArrayDeque does not accept null elements.
        LinkedList<TreeNode> pending = new LinkedList<>();
        pending.add(root);
        boolean sawGap = false;
        while (!pending.isEmpty()) {
            TreeNode node = pending.poll();
            if (node == null) {
                sawGap = true;
                continue;
            }
            if (sawGap) return false;
            pending.add(node.left);
            pending.add(node.right);
        }
        return true;
    }
}
