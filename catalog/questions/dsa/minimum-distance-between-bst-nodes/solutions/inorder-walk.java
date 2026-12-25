class Solution {
    public int minDiffInBST(TreeNode root) {
        Deque<TreeNode> pending = new ArrayDeque<>();
        int best = Integer.MAX_VALUE;
        Integer prev = null;
        TreeNode node = root;
        // Left, then node, then right: the values come out from smallest to largest.
        while (node != null || !pending.isEmpty()) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode current = pending.pop();
            int value = current.val;
            if (prev != null) {
                int gap = value - prev;
                best = Math.min(best, gap);
            }
            prev = value;
            node = current.right;
        }
        return best;
    }
}
