class Solution {
    public TreeNode balanceBst(TreeNode root) {
        // Read the values in order with an explicit stack, so a 10,000-node chain never overflows the call stack.
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode top = pending.pop();
            values.add(top.val);
            node = top.right;
        }
        return buildRange(values, 0, values.size());
    }

    private TreeNode buildRange(List<Integer> values, int lo, int hi) {
        // Builds the tree for the positions from lo up to, but not including, hi.
        if (lo >= hi) return null;
        int mid = (lo + hi) / 2;
        TreeNode made = new TreeNode(values.get(mid));
        made.left = buildRange(values, lo, mid);
        made.right = buildRange(values, mid + 1, hi);
        return made;
    }
}
