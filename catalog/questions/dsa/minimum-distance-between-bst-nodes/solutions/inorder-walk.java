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
            node = pending.pop();
            if (prev != null) best = Math.min(best, node.val - prev);
            prev = node.val;
            node = node.right;
        }
        return best;
    }
}
